using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Obsolete("This class is obsolete - use the specialized Office services instead for conversions", false)]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocumentToPublishingPageConversionException : Exception
{
	private const string SerializeNameResult = "transformResult";

	private const string SerializeNameWarnings = "transformWarnings";

	private SPFileConversionResult result;

	private string transformerWarnings;

	private PublishingPage newPage;

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public SPFileConversionResult TransformResultCode => result;

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public string TransformWarnings => transformerWarnings;

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public PublishingPage TransformedPage => newPage;

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(info, "info");
		info.AddValue("transformResult", checked((uint)result));
		info.AddValue("transformWarnings", transformerWarnings);
		base.GetObjectData(info, context);
	}

	private DocumentToPublishingPageConversionException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		result = (SPFileConversionResult)checked((int)si.GetUInt32("transformResult"));
		transformerWarnings = si.GetString("transformResult");
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public DocumentToPublishingPageConversionException()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		result = (SPFileConversionResult)4;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public DocumentToPublishingPageConversionException(string s, Exception e)
		: base(s, e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		result = (SPFileConversionResult)4;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public DocumentToPublishingPageConversionException(string s)
		: base(s)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		result = (SPFileConversionResult)4;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public DocumentToPublishingPageConversionException(string s, SPFileConversionResult result)
		: base(s)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		this.result = result;
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead for conversions", false)]
	public DocumentToPublishingPageConversionException(string s, string warnings, PublishingPage page)
		: base(s)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		result = (SPFileConversionResult)0;
		transformerWarnings = warnings;
		newPage = page;
	}
}
