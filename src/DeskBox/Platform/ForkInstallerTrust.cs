// GOXF/DeskBox fork. Shared source file: compiled into DeskBox AND
// DeskBox.Updater (linked in DeskBox.Updater.csproj), like
// AuthenticodeTrustVerifier.cs. BCL only.

using Microsoft.Win32.SafeHandles;

#if DESKBOX_UPDATER
namespace DeskBox.UpdaterPlatform;
#else
namespace DeskBox.Platform;
#endif

/// <summary>
/// Fork installers built by the release-custom workflow are not
/// Authenticode-signed, so the upstream publisher check
/// (<see cref="AuthenticodeTrustVerifier"/>, CN=Tianyu Zhu) would reject every
/// fork self-update. Policy (user decision 2026-12-06):
/// <list type="bullet">
/// <item>officially signed installer: passes unchanged;</item>
/// <item>completely unsigned installer: passes; its integrity rests on the
/// SHA-256 from the fork's GitHub release, which every caller checks before
/// this verifier runs;</item>
/// <item>signed by anyone else, bad digest, explicit distrust or any other
/// failure: rejected unchanged.</item>
/// </list>
/// Only the default verifiers use this; injected test verifiers are untouched.
/// </summary>
internal static class ForkInstallerTrust
{
    internal const string UnsignedAcceptedReason = "GOXF fork: unsigned installer accepted on verified SHA-256";

    public static AuthenticodeVerificationResult VerifyFile(string? filePath) =>
        Relax(AuthenticodeTrustVerifier.VerifyFile(filePath));

    public static AuthenticodeVerificationResult VerifyFile(string? filePath, SafeFileHandle? openFileHandle) =>
        Relax(AuthenticodeTrustVerifier.VerifyFile(filePath, openFileHandle));

    internal static AuthenticodeVerificationResult Relax(AuthenticodeVerificationResult result)
    {
        if (result.IsTrustedOfficialRelease)
        {
            return result;
        }

        bool unsigned =
            result.WinTrustStatus == AuthenticodeTrustVerifier.TrustENoSignature &&
            !result.HasAnyValidAuthenticodeSignature &&
            string.IsNullOrEmpty(result.SignerCommonName);
        return unsigned
            ? result with { IsTrustedOfficialRelease = true, FailureReason = UnsignedAcceptedReason }
            : result;
    }
}
