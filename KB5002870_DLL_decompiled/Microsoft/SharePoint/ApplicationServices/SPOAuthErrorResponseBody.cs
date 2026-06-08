using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices;

[DataContract]
internal class SPOAuthErrorResponseBody
{
	[DataMember(Name = "error", EmitDefaultValue = false)]
	public string Category { get; private set; }

	[DataMember(Name = "error_description", EmitDefaultValue = false)]
	public string Description { get; private set; }

	public SPOAuthErrorResponseBody(Exception ex)
	{
		Description = ex.Message;
		if (ex is SPOAuthException ex2)
		{
			Description = ex2.Description;
			Category = ex2.Category;
		}
	}
}
