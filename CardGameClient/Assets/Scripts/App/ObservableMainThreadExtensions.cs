using System;
using R3;

namespace CardGame.Client.App
{
    public static class ObservableMainThreadExtensions
    {
        public static Observable<T> ObserveOnMainThread<T>(this Observable<T> source)
        {
            return Observable.Create<T>(observer =>
                source.Subscribe(
                    value => AppRoot.Instance.EnqueueMainThread(() => observer.OnNext(value)),
                    error => AppRoot.Instance.EnqueueMainThread(() => observer.OnErrorResume(error)),
                    result => AppRoot.Instance.EnqueueMainThread(() => observer.OnCompleted(result))));
        }
    }
}
