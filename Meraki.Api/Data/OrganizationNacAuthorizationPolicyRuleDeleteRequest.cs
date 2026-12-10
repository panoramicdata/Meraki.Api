namespace Meraki.Api.Data;

/// <summary>
/// Request to delete a rule from a NAC authorization policy. The body is optional in the spec: pass new() to send no version.
/// </summary>
[DataContract]
public class OrganizationNacAuthorizationPolicyRuleDeleteRequest
{
	/// <summary>
	/// Source policy version of the policy set containing this rule
	/// </summary>
	[DataMember(Name = "sourcePolicyVersion")]
	public string? SourcePolicyVersion { get; set; }
}
