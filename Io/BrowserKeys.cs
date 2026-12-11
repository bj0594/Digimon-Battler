namespace DigimonBattler.Io;

// Turns a key from the browser (the key of a keyboard event, like "ArrowUp")
// into the ConsoleKeyInfo the game reads. The game only uses the arrows, Enter and Esc.
public static class BrowserKeys
{
    public static ConsoleKeyInfo? FromBrowser(string key) => key switch
    {
        "ArrowUp" => Special(ConsoleKey.UpArrow, '\0'),
        "ArrowDown" => Special(ConsoleKey.DownArrow, '\0'),
        "ArrowLeft" => Special(ConsoleKey.LeftArrow, '\0'),
        "ArrowRight" => Special(ConsoleKey.RightArrow, '\0'),
        "Enter" => Special(ConsoleKey.Enter, '\r'),
        "Escape" => Special(ConsoleKey.Escape, '\u001b'),
        _ => null,
    };

    private static ConsoleKeyInfo Special(ConsoleKey key, char character) =>
        new(character, key, false, false, false);
}
