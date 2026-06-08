using System;
using System.Net;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal class MigrationDocumentResult
{
	internal HttpStatusCode StatusCode { get; set; }

	internal string Content { get; set; }

	internal DateTime RetryAfter { get; set; }
}
