using System.Collections.Generic;

public interface IGameMenu
{
    bool IsOpen { get; }
    void Close();
}

public static class GameMenus
{
    static readonly List<IGameMenu> menus = new();

    public static bool AnyOpen
    {
        get
        {
            foreach (var menu in menus)
                if (menu.IsOpen) return true;

            return false;
        }
    }

    public static bool BlocksGameplay =>
        AnyOpen || GameManager.Instance.CurrentState != GameState.Playing;

    public static void Register(IGameMenu menu)
    {
        if (menu != null && !menus.Contains(menu)) menus.Add(menu);
    }

    public static void Unregister(IGameMenu menu)
    {
        menus.Remove(menu);
    }

    public static void CloseOthers(IGameMenu keep)
    {
        for (int i = menus.Count - 1; i >= 0; i--)
        {
            var menu = menus[i];
            if (menu != keep && menu.IsOpen) menu.Close();
        }
    }

    public static bool CloseAll()
    {
        bool closed = false;

        for (int i = menus.Count - 1; i >= 0; i--)
        {
            var menu = menus[i];
            if (!menu.IsOpen) continue;

            menu.Close();
            closed = true;
        }

        return closed;
    }
}
