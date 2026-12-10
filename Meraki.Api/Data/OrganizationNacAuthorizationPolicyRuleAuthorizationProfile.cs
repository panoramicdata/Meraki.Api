namespace Meraki.Api.Data;

/// <summary>
/// Authorization profile associated with a NAC authorization rule
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleAuthorizationProfile
{
	/// <summary>
	/// Result of Authorization profile: DENY, DROP or PERMIT
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "result")]
	public string Result { get; set; } = string.Empty;

	/// <summary>
	/// VLAN assignment
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "vlan")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue? Vlan { get; set; }

	/// <summary>
	/// Cisco Adaptive Policy (formerly TrustSec SGT) assignment
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "adaptivePolicy")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue? AdaptivePolicy { get; set; }

	/// <summary>
	/// Voice domain classification. The value is 'true' or 'false' as a string
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "voiceDomain")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue? VoiceDomain { get; set; }

	/// <summary>
	/// Meraki Group Policy assignment
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "groupPolicy")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue? GroupPolicy { get; set; }

	/// <summary>
	/// Identity Pre-Shared Key (iPSK). Responses do not expose the configured passphrase
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "ipsk")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileIpsk? Ipsk { get; set; }

	/// <summary>
	/// SmartPort profile applied on switch ports during authorization
	/// </summary>
	[ApiAccess(ApiAccess.ReadWrite)]
	[DataMember(Name = "smartPortProfile")]
	public OrganizationNacAuthorizationPolicyRuleAuthorizationProfileValue? SmartPortProfile { get; set; }
}
