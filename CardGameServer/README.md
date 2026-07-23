# CardGameServer

Unity 클라이언트([CardGameClient](../CardGameClient))와 연동되는 카드 게임 백엔드 서버입니다.  
REST API로 인증·유저·카드 데이터를 제공하고, SignalR로 실시간 매칭 및 대전을 처리합니다.

## 사전 요구 사항

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [`dotnet-ef 9.x` CLI 도구](https://learn.microsoft.com/ef/core/cli/dotnet)
- MySQL 8.x (로컬 또는 원격 인스턴스)
- (선택) Unity 클라이언트와 연동 시 [CardGameClient](../CardGameClient) 저장소

## 로컬에서 시작하기

### 1. MySQL Container 생성

Docker로 로컬 MySQL 컨테이너를 하나 띄웁니다.

```bash
docker run -d \
  --name cardgame-mysql \
  -e MYSQL_ROOT_PASSWORD=rootpass \
  -e MYSQL_DATABASE=cardgame_db \
  -p 3306:3306 \
  mysql:8.4
```

정상 실행 여부는 아래 명령으로 확인할 수 있습니다.

```bash
docker ps
```

### 2. 연결 문자열 설정

`CardGameServer/appsettings.json`의 `ConnectionStrings:DefaultConnection`을 앞서 생성한 MySQL DB의 설정에 맞게 수정합니다.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=cardgame_db;User=root;Password=your_password;"
  }
}
```

### 3. `dotnet ef` 설치

dotnet-ef 전역 도구가 아직 없다면 먼저 설치합니다. 버전은 9.x 버전이 필요합니다.

```bash
dotnet tool install --global dotnet-ef --version 9.*
```

다음의 명령어로 설치 여부를 확인할 수 있습니다.

```bash
dotnet ef --version
```

### 4. ASP.NET Identity 포함 데이터베이스 생성

이 프로젝트는 `ASP.NET Core Identity`를 `Entity Framework Core`와 함께 사용합니다.  
따라서 `dotnet ef database update`를 실행하면 자동으로 MySQL 데이터베이스가 생성됩니다.

```bash
dotnet ef database update --project CardGameServer --startup-project CardGameServer
```

MySQL DB를 확인해 다음의 테이블들이 있는 것을 확인할 수 있습니다.

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserRoles`
- `AspNetUserClaims`
- `AspNetUserLogins`
- `AspNetUserTokens`
- `AspNetRoleClaims`

### 5. 서버 실행

```bash
dotnet run --project CardGameServer
```

## 도커로 시작하기

서버 이미지만 Docker로 빌드·실행하는 방법입니다.  
MySQL은 [로컬에서 시작하기](#로컬에서-시작하기)의 MySQL Container 생성 절차 등으로 미리 준비되어 있어야 합니다.  
서버는 시작 시 `MigrateAsync`로 DB 마이그레이션을 적용하므로, 별도 `dotnet ef database update`는 필요하지 않습니다.

### 사전 요구 사항

- [Docker](https://docs.docker.com/get-docker/)
- 접근 가능한 MySQL 인스턴스

### 1. 이미지 빌드

저장소 루트(`CardGameServer/`)에서 아래 명령을 실행합니다.

```bash
docker build -t cardgame-server .
```

### 2. 컨테이너 실행

연결 문자열은 환경 변수 `ConnectionStrings__DefaultConnection`으로 주입합니다.  
아래 예시는 호스트에서 실행 중인 MySQL(`localhost:3306`)에 연결합니다.

```bash
docker run --rm -d \
  --name cardgame-server \
  -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;Port=3306;Database=cardgame_db;User=root;Password=rootpass;" \
  cardgame-server
```

macOS / Windows Docker Desktop에서는 `host.docker.internal`로 호스트의 MySQL에 접근할 수 있습니다.  
Linux에서는 `--add-host=host.docker.internal:host-gateway`를 추가하세요.

서버는 `http://localhost:8080`에서 수신합니다. Unity 클라이언트와 연동할 때 base URL을 이 주소에 맞춥니다.

### 3. 동작 확인

```bash
curl http://localhost:8080/api/version
docker logs -f cardgame-server
```

### 4. 종료

```bash
docker stop cardgame-server
```

## API 개요


모든 REST 요청(버전 확인 API 제외)에는 `Client-Version` 헤더가 필요합니다.  
`appsettings.json`의 `ClientVersion:RequiredVersion`과 일치하지 않으면 `426 Upgrade Required`가 반환됩니다.
일부 요청에는 JWT Bearer 토큰 인증이 필요합니다.

### 인증 (`/api/auth`)

 - `/api/auth/register`: POST, 회원가입
 - `/api/auth/login`: POST, 로그인 (Access/Refresh 토큰 발급)
 - `/api/auth/refresh`: POST, 토큰 갱신
 - `/api/auth/logout`: GET, 로그아웃 (Refresh 토큰 무효화)

### 유저 (`/api/user`)

 - `/api/user/me`: GET, 내 프로필 조회 (인증 필요)
 - `/api/user/add-currency`: POST, 재화 추가 (인증 필요)

### 카드 (`/api/cards`)

 - `/api/cards/manifest`: GET, 카드 메타데이터(매니페스트) 조회
 - `/api/cards/my`: GET, 보유 카드 목록 조회 (인증 필요)

### 버전 (`/api/version`)

 - `/api/version`: GET, 클라이언트 필수 버전 조회 (`Client-Version` 헤더 불필요)

## SignalR 게임 허브

엔드포인트: `/hub/game`  
연결 시 JWT Bearer 토큰 인증이 필요합니다.

### 클라이언트 → 서버 메서드

 - `FindMatch`: 매칭 대기열 등록
 - `CancelMatchmaking`: 매칭 취소
 - `JoinBattle`: 대전 세션 참가
 - `PlayCard`: 카드 사용
 - `Attack`: 공격
 - `EndTurn`: 턴 종료
 - `Surrender`: 항복

### 서버 → 클라이언트 이벤트

 - `MatchmakingStarted`: 매칭 대기 시작
 - `MatchFound`: 상대 발견
 - `MatchmakingCanceled`: 매칭 취소됨
 - `BattleState`: 현재 대전 상태 갱신
 - `BattleEvent`: 전투 이벤트 (카드 플레이, 공격 등)
 - `PlayerDisconnected`: 상대 연결 끊김

## CardGame.Contracts

`CardGame.Contracts`는 서버와 Unity 클라이언트가 공유하는 요청/응답 DTO 프로젝트입니다.  
`netstandard2.1`을 타겟으로 하여 Unity에서도 참조할 수 있습니다.

클라이언트로 빌드 결과물을 복사하려면:

```bash
./scripts/copy-contracts-to-client.sh
```

옵션:

- `-c, --configuration <Debug|Release>` — 빌드 구성 (기본: Debug)
- `--no-build` — 빌드 생략 후 기존 산출물만 복사

복사 대상: `../CardGameClient/Assets/Plugins/`

## 로그

Serilog가 다음 위치에 로그를 기록합니다.

- 콘솔
- `CardGameServer/logs/log-YYYYMMDD.txt` (일별 롤링)

## 솔루션 빌드

```bash
dotnet build CardGameServer.sln
```

## 관련 저장소

- [CardGameClient](../CardGameClient) — Unity 게임 클라이언트
