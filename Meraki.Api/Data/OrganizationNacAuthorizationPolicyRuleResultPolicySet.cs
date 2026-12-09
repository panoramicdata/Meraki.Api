namespace Meraki.Api.Data;

/// <summary>
/// The authorization policy set associated to a rule
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleResultPolicySet
{
	/// <summary>
	/// ID of the authorization policy set associated to the rule
	/// </summary>
	[ApiAccess(ApiAccess.Read)]
	[DataMember(Name = "policysetId")]
	public string PolicySetId { get; set; } = string.Empty;
}
