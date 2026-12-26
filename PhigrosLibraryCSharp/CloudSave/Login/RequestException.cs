using System.Net;

namespace PhigrosLibraryCSharp.CloudSave.Login;
/// <summary>
/// An exception that will be thrown to user if a request to TapTap or the cloud server failed.
/// The status code is available through <see cref="HttpRequestException.StatusCode"/>.
/// </summary>
public class RequestException : HttpRequestException
{
	/// <summary>
	/// The reason why a request failed.
	/// </summary>
	public enum FailingType
	{
		/// <summary>
		/// The user has not authorized the login yet.
		/// </summary>
		Pending,
		/// <summary>
		/// The user denied the login.
		/// </summary>
		Denied,
		/// <summary>
		/// The server is waiting for the user to authorize the login.
		/// </summary>
		Waiting,
		/// <summary>
		/// The server sent an empty error.
		/// </summary>
		None,
		/// <summary>
		/// Any other failure, including all failed cloud-save and LeanCloud requests.
		/// </summary>
		Unknown
	}

	/// <summary>
	/// The reason why the request failed.
	/// </summary>
	public FailingType Failing { get; }
	internal RequestException(string message, HttpStatusCode code, FailingType type)
		: base(message, null, code)
	{
		this.Failing = type;
	}

	/// <summary>
	/// Returns a <see cref="string"/> form of this instance.
	/// </summary>
	/// <returns>A <see cref="string"/> representing this instance.</returns>
	public override string ToString()
	{
		return $"{this.Failing}, {this.StatusCode}: {this.Message}";
	}
}
