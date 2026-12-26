namespace PhigrosLibraryCSharp;

/// <summary>
/// Thrown when an argument supplied to a method is out of range (where getting max value is possible)
/// </summary>
public class MaxValueArgumentOutOfRangeException : ArgumentOutOfRangeException
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MaxValueArgumentOutOfRangeException"/> class without any details.
	/// </summary>
	public MaxValueArgumentOutOfRangeException()
		: base()
	{
	}
	/// <summary>
	/// Initializes a new instance of the <see cref="MaxValueArgumentOutOfRangeException"/> class.
	/// </summary>
	/// <param name="paramName">The name of the parameter that is out of range.</param>
	/// <param name="actualValue">The value of the argument.</param>
	/// <param name="maxValue">The max value that the method accepts.</param>
	/// <param name="message">
	/// The error message. If <see langword="null"/>, a default message containing <paramref name="maxValue"/> is used.
	/// </param>
	/// <remarks>
	/// <see cref="ArgumentOutOfRangeException.Message"/> also includes <paramref name="paramName"/> and
	/// <paramref name="actualValue"/> when they are not <see langword="null"/>.
	/// </remarks>
	public MaxValueArgumentOutOfRangeException(string? paramName, object? actualValue, object? maxValue, string? message = null)
		: base(paramName, actualValue, message ?? $"The value is out of range (max value: {maxValue}).")
	{
		this.MaxValue = maxValue;
	}

	/// <summary>
	/// The max value that the method accepts.
	/// </summary>
	public object? MaxValue { get; }
}
