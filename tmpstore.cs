using System;
using System.Runtime.InteropServices;
using System.Text;
using TakeCommand.Plugin;

public class tmpstore : ITCCPlugin
{
    private static readonly string[] _tmpSlots = new string[10];

    private static readonly TCCPluginInfo _info = new TCCPluginInfo
    {
        Name = "tmpstore",
        Author = "Joe Caverly",
        Email = "jlcaverly@pm.me",
        WWW = "https://github.com/JoeC4281/tmpstore",
        Description = "Store command output to slots in memory",
        Functions = "COMPWITH,TMPSTORE,@TMPREAD,",
        Major = 2026,
        Minor = 12,
        Build = 18
    };

    public TCCPluginInfo GetPluginInfo() => _info;

    public bool Initialize() => true;

    public bool Shutdown(bool end) => true;

    // Usage: TMPSTORE 0 command-to-run
    // Captures the command's output into slot 0.
    public int TMPSTORE(StringBuilder args)
    {
        string input = args.ToString().Trim();

        int separator = input.IndexOf(' ');
        if (separator < 1)
        {
            Console.Error.WriteLine("Usage: TMPSTORE 0 command-to-run");
            return 1;
        }

        string slotText = input.Substring(0, separator);
        string command = input.Substring(separator + 1).Trim();

        if (!int.TryParse(slotText, out int slot) ||
            slot < 0 || slot >= _tmpSlots.Length)
        {
            Console.Error.WriteLine("TMPSTORE: slot must be 0 through 9");
            return 1;
        }

        if (command.Length == 0)
        {
            Console.Error.WriteLine("TMPSTORE: missing command");
            return 1;
        }

        try
        {
            String result = TakeCommand.PluginHost.InvokeCommand("echo %@option[NoClobber]");
            Console.WriteLine($"No Clobber:  {result}");
            _tmpSlots[slot] = TakeCommand.PluginHost.InvokeCommand(command);
            return 0;
        }
        catch (InvalidOperationException ex)
        {
            Console.Error.WriteLine("TMPSTORE: " + ex.Message);
            return 1;
        }
    }

     // Usage: %@TMPREAD[0]
    public int f_TMPREAD(StringBuilder args)
    {
        string slotText = args.ToString().Trim();

        if (!int.TryParse(slotText, out int slot) ||
            slot < 0 ||
            slot >= _tmpSlots.Length)
        {
            args.Clear();
            return 1;
        }

        args.Clear();
        args.Append(_tmpSlots[slot] ?? "");
        return 0;
    }

    public int COMPWITH(StringBuilder args)
    {
#if NET48
        Console.WriteLine("Compiled for .NET Framework 4.8");
#elif NET11_0
        Console.WriteLine("Compiled for .NET 11");
#else
        Console.WriteLine("Compiled for an unknown target framework");
#endif

        Console.WriteLine(RuntimeInformation.FrameworkDescription);
        Console.Out.Flush();
        return 0;
    }
}
