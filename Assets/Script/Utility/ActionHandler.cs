using System;

public static class ActionHandler
{
    public static Action randomHintAction;
    public static Action undoHintAction;
    public static Action fillHintAction;

    public static Action<string, bool> resultAction;
}
