using System;

namespace DesktopAIChat.Models;

public class Message
{
    public string Text { get; set; } = string.Empty;
    public string Role  { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}