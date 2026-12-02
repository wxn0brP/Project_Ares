namespace Ares;

internal static class VersionComparer
{
    public static bool IsOlder(string localVersion, string remoteVersion)
    {
        List<string> local = localVersion.Split('.').ToList();
        List<string> remote = remoteVersion.Split('.').ToList();
        if (local.Count == 0 || remote.Count == 0)
        {
            return false;
        }

        if (local.Count < remote.Count)
        {
            for (int i = local.Count; i < remote.Count; i++)
            {
                local.Add("0");
            }
        }
        else if (remote.Count < local.Count)
        {
            for (int i = remote.Count; i < local.Count; i++)
            {
                remote.Add("0");
            }
        }

        for (int i = 0; i < local.Count; i++)
        {
            _ = int.TryParse(local[i], out int localPart);
            _ = int.TryParse(remote[i], out int remotePart);
            if (localPart < remotePart)
            {
                return true;
            }

            if (localPart > remotePart)
            {
                return false;
            }
        }

        return false;
    }
}
