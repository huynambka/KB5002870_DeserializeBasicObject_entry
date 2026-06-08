using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListBloomFilter", ServerTypeId = "{987c1fdf-b1ce-4e29-893f-16727d0d154c}")]
public sealed class ListBloomFilter : ClientObject
{
	[Remote]
	public int BloomFilterSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BloomFilterSize");
			return (int)((ClientObject)this).ObjectData.Properties["BloomFilterSize"];
		}
	}

	[Remote]
	public double FalsePositiveRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("FalsePositiveRate");
			return (double)((ClientObject)this).ObjectData.Properties["FalsePositiveRate"];
		}
	}

	[Remote]
	public IList<string> HashedValueSet
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HashedValueSet");
			return (IList<string>)((ClientObject)this).ObjectData.Properties["HashedValueSet"];
		}
	}

	[Remote]
	public IList<int> IndexMap
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IndexMap");
			return (IList<int>)((ClientObject)this).ObjectData.Properties["IndexMap"];
		}
	}

	[Remote]
	public int ItemProcessedCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ItemProcessedCount");
			return (int)((ClientObject)this).ObjectData.Properties["ItemProcessedCount"];
		}
	}

	[Remote]
	public int K
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("K");
			return (int)((ClientObject)this).ObjectData.Properties["K"];
		}
	}

	[Remote]
	public int LastListItemIdProcessed
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastListItemIdProcessed");
			return (int)((ClientObject)this).ObjectData.Properties["LastListItemIdProcessed"];
		}
	}

	[Remote]
	public int MaxItemCount
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaxItemCount");
			return (int)((ClientObject)this).ObjectData.Properties["MaxItemCount"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public ListBloomFilter(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "BloomFilterSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BloomFilterSize"] = reader.ReadInt32();
			break;
		case "FalsePositiveRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["FalsePositiveRate"] = reader.ReadDouble();
			break;
		case "HashedValueSet":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HashedValueSet"] = reader.ReadList<string>();
			break;
		case "IndexMap":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IndexMap"] = reader.ReadList<int>();
			break;
		case "ItemProcessedCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ItemProcessedCount"] = reader.ReadInt32();
			break;
		case "K":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["K"] = reader.ReadInt32();
			break;
		case "LastListItemIdProcessed":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastListItemIdProcessed"] = reader.ReadInt32();
			break;
		case "MaxItemCount":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaxItemCount"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
