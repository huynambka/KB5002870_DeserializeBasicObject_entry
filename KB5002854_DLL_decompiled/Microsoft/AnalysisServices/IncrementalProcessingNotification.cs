using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("4F28BDB9-2D17-4AD0-B049-A638BE8E48D4")]
public sealed class IncrementalProcessingNotification : QueryNotification
{
	private string tableID;

	private string processingQuery;

	[XmlElement(IsNullable = false)]
	public string TableID
	{
		get
		{
			return tableID;
		}
		set
		{
			tableID = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string ProcessingQuery
	{
		get
		{
			return processingQuery;
		}
		set
		{
			processingQuery = value;
		}
	}

	public IncrementalProcessingNotification()
	{
	}

	public IncrementalProcessingNotification(string query, string tableId, string processingQuery)
		: base(query)
	{
		TableID = tableId;
		ProcessingQuery = processingQuery;
	}

	public IncrementalProcessingNotification CopyTo(IncrementalProcessingNotification obj)
	{
		CopyTo((QueryNotification)obj);
		obj.TableID = TableID;
		obj.ProcessingQuery = ProcessingQuery;
		return obj;
	}

	public override QueryNotification Clone()
	{
		return CopyTo(new IncrementalProcessingNotification());
	}
}
