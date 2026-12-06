using DeskBox.Platform;

namespace DeskBox.Tests;

/// <summary>GOXF fork: unsigned fork installers pass, foreign or broken signatures don't.</summary>
public sealed class ForkInstallerTrustTests
{
    private static AuthenticodeVerificationResult Result(
        bool trusted, bool anyValid, int status, string? cn, string reason = "x") =>
        new(trusted, anyValid, status, cn, null, reason);

    [Fact]
    public void OfficialSignature_PassesUnchanged()
    {
        AuthenticodeVerificationResult official = Result(true, true, 0, "Tianyu Zhu", string.Empty);
        Assert.Equal(official, ForkInstallerTrust.Relax(official));
    }

    [Fact]
    public void Unsigned_IsAccepted()
    {
        AuthenticodeVerificationResult relaxed = ForkInstallerTrust.Relax(
            Result(false, false, AuthenticodeTrustVerifier.TrustENoSignature, null, "Unsigned"));
        Assert.True(relaxed.IsTrustedOfficialRelease);
        Assert.Equal(ForkInstallerTrust.UnsignedAcceptedReason, relaxed.FailureReason);
    }

    [Fact]
    public void SignedBySomeoneElse_IsRejected()
    {
        Assert.False(ForkInstallerTrust.Relax(Result(false, true, 0, "Someone Else")).IsTrustedOfficialRelease);
    }

    [Theory]
    [InlineData(AuthenticodeTrustVerifier.TrustEBadDigest)]
    [InlineData(AuthenticodeTrustVerifier.TrustEExplicitDistrust)]
    [InlineData(AuthenticodeTrustVerifier.CertEUntrustedRoot)]
    [InlineData(AuthenticodeTrustVerifier.TrustESubjectNotTrusted)]
    public void TamperedOrDistrusted_IsRejected(int status)
    {
        Assert.False(ForkInstallerTrust.Relax(Result(false, false, status, null)).IsTrustedOfficialRelease);
    }

    [Fact]
    public void NoSignatureStatusButSignerName_IsRejected()
    {
        Assert.False(ForkInstallerTrust.Relax(
            Result(false, false, AuthenticodeTrustVerifier.TrustENoSignature, "Someone Else")).IsTrustedOfficialRelease);
    }
}
