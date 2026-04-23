using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class BypassCertificateHandler : CertificateHandler
{
    // Override the ValidateCertificate method to always return true, bypassing SSL certificate check.
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;

    }
}
