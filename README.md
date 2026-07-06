# CardGame

카드 게임 프로젝트의 루트 저장소입니다.  
이 저장소는 Unity 기반 `Client`와 ASP.NET Core 기반 `Server`로 구성됩니다.

## 프로젝트 구성

- `CardGameClient/` - Unity 클라이언트
- `CardGameServer/` - ASP.NET Core 서버

## Client

`CardGameClient`는 실제 게임 플레이를 담당하는 Unity 클라이언트 프로젝트입니다.
실행을 위해 Unity `6000.3.11f1` 버전이 필요합니다.

## Server

서버는 인증, 유저 데이터, 카드 데이터, 실시간 매칭/대전 기능을 제공하는 ASP.NET Core 백엔드입니다.
자세한 설명은 아래 문서를 참고하세요.

- [CardGameServer README](./CardGameServer/README.md)
