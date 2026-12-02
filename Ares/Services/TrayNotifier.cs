namespace Ares;

internal static class TrayNotifier
{
    public static void ShowBalloon(
        string title,
        string text,
        string iconPath = AppPaths.LogoFile,
        EventHandler? onClick = null,
        int timeout = 3000,
        ToolTipIcon icon = ToolTipIcon.Info
    )
    {
        NotifyIcon notifyIcon = new();
        try
        {
            notifyIcon.Icon = new Icon(iconPath);
            notifyIcon.BalloonTipTitle = title;
            notifyIcon.BalloonTipText = text;
            notifyIcon.BalloonTipIcon = icon;

            if (onClick is not null)
            {
                notifyIcon.BalloonTipClicked += onClick;
            }

            notifyIcon.Visible = true;
            notifyIcon.ShowBalloonTip(timeout);

            _ = Task.Delay(timeout + 1000).ContinueWith(_ => notifyIcon.Dispose());
        }
        catch
        {
            notifyIcon.Dispose();
        }
    }
}
