using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch")]
internal sealed class ConvertBatchRequest
{
	private IDictionary<ulong, ConvertBatchJob> m_jobs;

	private ICollection<ConvertBatchItem> m_items;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch")]
	public IDictionary<ulong, ConvertBatchJob> Jobs
	{
		get
		{
			return m_jobs;
		}
		set
		{
			m_jobs = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch")]
	public ICollection<ConvertBatchItem> Items
	{
		get
		{
			return m_items;
		}
		set
		{
			m_items = value;
		}
	}
}
