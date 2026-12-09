namespace Meraki.Api.Data;

/// <summary>
/// Identity Pre-Shared Key (iPSK) in a NAC authorization profile
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleAuthorizationProfileIpsk
{
	/// <summary>
	/// iPSK value. Masked in responses
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "value")]
	public string Value { get; set; } = string.Empty;

	/// <summary>
	/// iPSK value type
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "type")]
	public string Type { get; set; } = string.Empty;

	/// <summary>
	/// True when the iPSK is configured but masked; in a request, true preserves the configured value
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "isMasked")]
	public bool? IsMasked { get; set; }

	/// <summary>
	/// Per-client iPSK mode: clientIpskOnly, clientIpskWithDefaultFallback or overrideClientIpsk
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "mode")]
	public string? Mode { get; set; }
}
