namespace DummyJson.Client.Http;

/// <summary>The request never produced an HTTP response (DNS failure, timeout, connection reset...).</summary>
public sealed class ApiTransportException(string message, Exception? innerException)
    : Exception(message, innerException);

/// <summary>The API responded, but the body did not match the expected contract.</summary>
public sealed class ApiContractException(string message, Exception? innerException = null)
    : Exception(message, innerException);
