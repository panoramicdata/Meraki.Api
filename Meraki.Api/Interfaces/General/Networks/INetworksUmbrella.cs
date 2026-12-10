namespace Meraki.Api.Interfaces.General.Networks;

/// <summary>
/// I Networks Umbrella
/// </summary>
public interface INetworksUmbrella
{
	/// <summary>
	/// Show network-wide Umbrella account settings.
	/// This endpoint is in beta.
	/// GET /networks/{networkId}/umbrella/account
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The network-wide Umbrella account settings</returns>
	[ApiOperationId("getNetworkUmbrellaAccount")]
	[Get("/networks/{networkId}/umbrella/account")]
	Task<NetworkUmbrellaAccount> GetNetworkUmbrellaAccountAsync(
		string networkId,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Update network-wide Umbrella account settings.
	/// This endpoint is in beta.
	/// PUT /networks/{networkId}/umbrella/account
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="request">The Umbrella API key and secret</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The updated network-wide Umbrella account settings</returns>
	[ApiOperationId("updateNetworkUmbrellaAccount")]
	[Put("/networks/{networkId}/umbrella/account")]
	Task<NetworkUmbrellaAccount> UpdateNetworkUmbrellaAccountAsync(
		string networkId,
		[Body] NetworkUmbrellaAccountUpdateRequest request,
		CancellationToken cancellationToken = default
	);

	/// <summary>
	/// Return the Umbrella protection policies available for applying on an SSID or Group Policy.
	/// This endpoint is in beta. The spec documents the response as a single policy object.
	/// GET /networks/{networkId}/umbrella/policies
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="networkId">Network ID</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The Umbrella policy</returns>
	[ApiOperationId("getNetworkUmbrellaPolicies")]
	[Get("/networks/{networkId}/umbrella/policies")]
	Task<NetworkUmbrellaPolicy> GetNetworkUmbrellaPoliciesAsync(
		string networkId,
		CancellationToken cancellationToken = default
	);
}
