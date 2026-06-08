using System.Diagnostics.CodeAnalysis;
using System.Text;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal sealed class ODataPayloadKindDetectionInfo
{
	private readonly ODataMediaType contentType;

	private readonly Encoding encoding;

	private readonly ODataMessageReaderSettings messageReaderSettings;

	private readonly IEdmModel model;

	public ODataMessageReaderSettings MessageReaderSettings => messageReaderSettings;

	public IEdmModel Model => model;

	internal ODataMediaType ContentType => contentType;

	internal ODataPayloadKindDetectionInfo(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
	{
		ExceptionUtils.CheckArgumentNotNull(messageInfo.MediaType, "messageInfo.MediaType");
		ExceptionUtils.CheckArgumentNotNull(messageReaderSettings, "readerSettings");
		contentType = messageInfo.MediaType;
		encoding = messageInfo.Encoding;
		this.messageReaderSettings = messageReaderSettings;
		model = messageInfo.Model;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "There is computation needed to get the encoding from the content type; thus a method.")]
	public Encoding GetEncoding()
	{
		return encoding ?? contentType.SelectEncoding();
	}
}
