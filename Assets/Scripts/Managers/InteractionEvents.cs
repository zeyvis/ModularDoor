using System;

public static class InteractionEvents
{

    public static event Action<string> OnInteractionStarted;
    public static event Action OnInteractionEnded;

    public static void TriggerInteractionStarted(string info) => OnInteractionStarted?.Invoke(info);
    public static void TriggerInteractionEnded() => OnInteractionEnded?.Invoke();
}