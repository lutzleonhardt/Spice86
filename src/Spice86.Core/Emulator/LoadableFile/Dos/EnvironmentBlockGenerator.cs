namespace Spice86.Core.Emulator.LoadableFile.Dos;

using Spice86.Core.Emulator.OperatingSystem;
using Spice86.Core.Emulator.OperatingSystem.Structures;

/// <summary>
/// A class that generates a process's environment block.
/// </summary>
public class EnvironmentBlockGenerator {
    private readonly EnvironmentVariables _environmentVariables;

    /// <summary>
    /// Initializes a new instance of the EnvironmentBlockGenerator class.
    /// </summary>
    /// <param name="environmentVariables">The master environment block from the DOS kernel.</param>
    public EnvironmentBlockGenerator(EnvironmentVariables environmentVariables) => _environmentVariables = environmentVariables;

    /// <summary>
    /// Returns a byte array containing a process's environment block.
    /// </summary>
    /// <returns>Byte array containing the process's environment block.</returns>
    public byte[] BuildEnvironmentBlock() {
        byte[] environmentStrings = _environmentVariables.EnvironmentBlock;
        byte[] fullBlock = new byte[environmentStrings.Length];
        environmentStrings.CopyTo(fullBlock, 0);
        return fullBlock;
    }
}
