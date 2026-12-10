namespace Meraki.Api.Interfaces.General.LiveTools;

/// <summary>
/// I Live Tools Cycle Port
/// </summary>
public interface ILiveToolsCyclePort
{
	/// <summary>
	/// Enqueue a job to perform a cycle port for the device on the specified ports. This endpoint has a sustained rate limit of one request every five seconds per device, with an allowed burst of five requests.
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="serial"></param>
	/// <param name="request"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("createDeviceLiveToolsCyclePort")]
	[Post("/devices/{serial}/liveTools/cyclePort")]
	[Obsolete("This route is not in Meraki's OpenAPI spec (GA 1.77.0, beta 1.77.0-beta.1). Use CreateDeviceLiveToolsPortsCycleAsync (POST /devices/{serial}/liveTools/ports/cycle).")]
	Task<DeviceLiveToolsCyclePortCreateResponse> CreateDeviceLiveToolsCyclePortAsync(
		string serial,
		[Body] DeviceLiveToolsCyclePortCreateRequest request,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Return a cycle port live tool job.
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="serial"></param>
	/// <param name="id"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	[ApiOperationId("getDeviceLiveToolsCyclePort")]
	[Get("/devices/{serial}/liveTools/cyclePort/{id}")]
	[Obsolete("This route is not in Meraki's OpenAPI spec (GA 1.77.0, beta 1.77.0-beta.1). Use GetDeviceLiveToolsPortsCycleAsync (GET /devices/{serial}/liveTools/ports/cycle/{id}).")]
	Task<DeviceLiveToolsCyclePortGetResponse> GetDeviceLiveToolsCyclePortAsync(
		string serial,
		string id,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Enqueue a job to perform a cycle port for the device on the specified ports. This endpoint has a sustained rate limit of one request every five seconds per device, with an allowed burst of five requests.
	/// POST /devices/{serial}/liveTools/ports/cycle
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="serial">Device serial</param>
	/// <param name="request">The ports to cycle and optional callback</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The queued cycle port job</returns>
	[ApiOperationId("createDeviceLiveToolsPortsCycle")]
	[Post("/devices/{serial}/liveTools/ports/cycle")]
	Task<DeviceLiveToolsCyclePortCreateResponse> CreateDeviceLiveToolsPortsCycleAsync(
		string serial,
		[Body] DeviceLiveToolsCyclePortCreateRequest request,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Return a cycle port live tool job.
	/// GET /devices/{serial}/liveTools/ports/cycle/{id}
	/// </summary>
	/// <exception cref="ApiException">Thrown when fails to make API call</exception>
	/// <param name="serial">Device serial</param>
	/// <param name="id">ID of the cycle port job</param>
	/// <param name="cancellationToken">The cancellation token</param>
	/// <returns>The cycle port job</returns>
	[ApiOperationId("getDeviceLiveToolsPortsCycle")]
	[Get("/devices/{serial}/liveTools/ports/cycle/{id}")]
	Task<DeviceLiveToolsCyclePortGetResponse> GetDeviceLiveToolsPortsCycleAsync(
		string serial,
		string id,
		CancellationToken cancellationToken = default);
}
