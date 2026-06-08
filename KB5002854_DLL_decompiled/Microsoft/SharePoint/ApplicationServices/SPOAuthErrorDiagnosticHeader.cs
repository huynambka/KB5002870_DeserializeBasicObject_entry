using System.Globalization;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.SharePoint.ApplicationServices;

[DataContract]
internal class SPOAuthErrorDiagnosticHeader
{
	[DataMember(Name = "", Order = 1, EmitDefaultValue = false)]
	public string ErrorCode { get; private set; }

	[DataMember(Name = "reason", Order = 2, EmitDefaultValue = false)]
	public string Description { get; private set; }

	[DataMember(Name = "category", Order = 3, EmitDefaultValue = false)]
	public string Category { get; private set; }

	public SPOAuthErrorDiagnosticHeader(SPOAuthException errorProvider)
	{
		ErrorCode = errorProvider.ErrorCode.ToString(CultureInfo.InvariantCulture);
		Description = errorProvider.Description;
		Category = errorProvider.Category.ToString();
	}

	internal string Serialize()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ErrorCode);
		if (!string.IsNullOrWhiteSpace(Description))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";reason={0}", new object[1] { SPOAuthHttpChallenge.EncodeForBearerChallenge(Description) });
		}
		if (!string.IsNullOrWhiteSpace(Category))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";category={0}", new object[1] { SPOAuthHttpChallenge.EncodeForBearerChallenge(Category) });
		}
		return stringBuilder.ToString();
	}
}
