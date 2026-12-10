namespace Meraki.Api.Interfaces.General.Organizations;
/// <summary>
/// I Organizations Nac Authorization
/// </summary>
public interface IOrganizationsNacAuthorization
{
	/// <summary>
	/// Get all nac authorization policy sets for this organization
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("getOrganizationNacAuthorizationPolicysets")]
	[Get("/organizations/{organizationId}/nac/authorization/policysets")]
	[Obsolete("This route is not in Meraki's OpenAPI spec (GA 1.77.0, beta 1.77.0-beta.1). Use GetOrganizationNacAuthorizationPoliciesAsync (GET /organizations/{organizationId}/nac/authorization/policies).")]
	Task<List<OrganizationNacAuthorizationPolicySet>> GetOrganizationNacAuthorizationPolicySetsAsync(
		string organizationId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Get all nac authorization policies for this organization.
	/// This endpoint is in beta.
	/// GET /organizations/{organizationId}/nac/authorization/policies
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId">Organization ID</param>
	/// <param name="policyIds">Optional filter by policy IDs</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The NAC authorization policies</returns>
	[ApiOperationId("getOrganizationNacAuthorizationPolicies")]
	[Get("/organizations/{organizationId}/nac/authorization/policies")]
	Task<List<OrganizationNacAuthorizationPolicy>> GetOrganizationNacAuthorizationPoliciesAsync(
		string organizationId,
		[AliasAs("policyIds[]")] List<string>? policyIds = null,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Create a rule in an authorization policy set of an organization.
	/// This endpoint is in beta.
	/// POST /organizations/{organizationId}/nac/authorization/policies/{policyId}/rules
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId">Organization ID</param>
	/// <param name="policyId">Policy ID</param>
	/// <param name="request">The rule to create</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The created rule</returns>
	[ApiOperationId("createOrganizationNacAuthorizationPolicyRule")]
	[Post("/organizations/{organizationId}/nac/authorization/policies/{policyId}/rules")]
	Task<OrganizationNacAuthorizationPolicyRuleResponse> CreateOrganizationNacAuthorizationPolicyRuleAsync(
		string organizationId,
		string policyId,
		[Body] OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Update an existing rule of an authorization policy set within an organization.
	/// This endpoint is in beta.
	/// PUT /organizations/{organizationId}/nac/authorization/policies/{policyId}/rules/{ruleId}
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId">Organization ID</param>
	/// <param name="policyId">Policy ID</param>
	/// <param name="ruleId">Rule ID</param>
	/// <param name="request">The rule changes</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The updated rule</returns>
	[ApiOperationId("updateOrganizationNacAuthorizationPolicyRule")]
	[Put("/organizations/{organizationId}/nac/authorization/policies/{policyId}/rules/{ruleId}")]
	Task<OrganizationNacAuthorizationPolicyRuleResponse> UpdateOrganizationNacAuthorizationPolicyRuleAsync(
		string organizationId,
		string policyId,
		string ruleId,
		[Body] OrganizationNacAuthorizationPolicyRuleCreateUpdateRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Delete a rule in an authorization policy set of an organization.
	/// This endpoint is in beta.
	/// DELETE /organizations/{organizationId}/nac/authorization/policies/{policyId}/rules/{ruleId}
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="organizationId">Organization ID</param>
	/// <param name="policyId">Policy ID</param>
	/// <param name="ruleId">Rule ID</param>
	/// <param name="request">The source policy version</param>
	/// <param name="cancellationToken">The cancellation token</param>
	[ApiOperationId("deleteOrganizationNacAuthorizationPolicyRule")]
	[Delete("/organizations/{organizationId}/nac/authorization/policies/{policyId}/rules/{ruleId}")]
	Task DeleteOrganizationNacAuthorizationPolicyRuleAsync(
		string organizationId,
		string policyId,
		string ruleId,
		[Body] OrganizationNacAuthorizationPolicyRuleDeleteRequest request,
		CancellationToken cancellationToken = default
	);
}
