using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ChartWebPartDataStorage
{
	public static bool TryLoad(string stateKey, string userIdentity, out ChartWebPart chartWebPart)
	{
		bool result = false;
		byte[] buffer = CustomSessionState.FetchBinaryData(stateKey);
		ChartWebPartSessionBlock chartWebPartSessionBlock = null;
		using (MemoryStream serializationStream = new MemoryStream(buffer))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			Type[] allowList = new Type[2]
			{
				typeof(ChartWebPartSessionBlock),
				typeof(ChartImageSessionBlock)
			};
			binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ValidatingBinder(new Microsoft.Office.Server.Security.SafeSerialization.AllowList(allowList), allowAllEnums: true, null);
			chartWebPartSessionBlock = (ChartWebPartSessionBlock)binaryFormatter.Deserialize(serializationStream);
		}
		chartWebPart = chartWebPartSessionBlock.ChartWebPart;
		if (string.Compare(chartWebPartSessionBlock.UserIdentity, userIdentity, StringComparison.CurrentCulture) == 0)
		{
			result = true;
		}
		buffer = null;
		return result;
	}

	public static string Save(ChartWebPart chartWebPart, string userIdentity)
	{
		ChartWebPartSessionBlock chartWebPartSessionBlock = new ChartWebPartSessionBlock();
		chartWebPartSessionBlock.ChartWebPart = chartWebPart;
		chartWebPartSessionBlock.UserIdentity = userIdentity;
		ChartWebPartSessionBlock graph = chartWebPartSessionBlock;
		IFormatter formatter = new BinaryFormatter();
		byte[] serializableData = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			formatter.Serialize(memoryStream, graph);
			serializableData = memoryStream.ToArray();
		}
		string result = CustomSessionState.StoreData(serializableData);
		serializableData = null;
		return result;
	}

	public static string Save(System.Web.UI.DataVisualization.Charting.Chart chart, string userIdentity)
	{
		Verify.ArgumentNotNull(chart, "chart", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotEmpty(userIdentity, "UserIdentity", 0u, ULSCat.msoulscat_mosschart);
		ChartImageSessionBlock graph;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			if (SPUtility.IsRightToLeft(SPContext.Current.Web, checked((uint)CultureInfo.CurrentUICulture.LCID)))
			{
				chart.ChartAreas[0].AxisX.IsReversed = !chart.ChartAreas[0].AxisX.IsReversed;
			}
			chart.SaveImage(memoryStream, Chart.FetchImageFormat(chart.ImageType));
			ChartImageSessionBlock chartImageSessionBlock = new ChartImageSessionBlock();
			chartImageSessionBlock.ImageType = chart.ImageType;
			chartImageSessionBlock.ImageBytes = memoryStream.ToArray();
			chartImageSessionBlock.UserIdentity = userIdentity;
			graph = chartImageSessionBlock;
		}
		IFormatter formatter = new BinaryFormatter();
		byte[] serializableData = null;
		using (MemoryStream memoryStream2 = new MemoryStream())
		{
			formatter.Serialize(memoryStream2, graph);
			serializableData = memoryStream2.ToArray();
		}
		string result = CustomSessionState.StoreData(serializableData);
		serializableData = null;
		return result;
	}

	public static string Save(DataSet dataSet, string UserIdentity)
	{
		DataSetSessionBlock dataSetSessionBlock = new DataSetSessionBlock();
		dataSetSessionBlock.UserIdentity = UserIdentity;
		dataSetSessionBlock.Data = dataSet;
		DataSetSessionBlock graph = dataSetSessionBlock;
		IFormatter formatter = new BinaryFormatter();
		byte[] serializableData = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			formatter.Serialize(memoryStream, graph);
			serializableData = memoryStream.ToArray();
		}
		string result = CustomSessionState.StoreData(serializableData);
		serializableData = null;
		return result;
	}

	public static bool TryLoad(string stateKey, string userIdentity, out DataSet dataSet)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		bool result = false;
		byte[] buffer = CustomSessionState.FetchBinaryData(stateKey);
		DataSetSessionBlock dataSetSessionBlock = null;
		using (MemoryStream serializationStream = new MemoryStream(buffer))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			Type[] allowList = new Type[2]
			{
				typeof(DataSetSessionBlock),
				typeof(ChartImageSessionBlock)
			};
			binaryFormatter.Binder = new Microsoft.Office.Server.Security.SafeSerialization.ValidatingBinder(new Microsoft.Office.Server.Security.SafeSerialization.AllowList(allowList), allowAllEnums: true, null);
			binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
			dataSetSessionBlock = (DataSetSessionBlock)binaryFormatter.Deserialize(serializationStream);
		}
		if (string.Compare(dataSetSessionBlock.UserIdentity, userIdentity, StringComparison.CurrentCulture) == 0)
		{
			result = true;
		}
		dataSet = dataSetSessionBlock.Data;
		buffer = null;
		return result;
	}

	public static void UpdateData(string stateKey, string UserIdentity, DataSet dataSet)
	{
		DataSetSessionBlock dataSetSessionBlock = new DataSetSessionBlock();
		dataSetSessionBlock.UserIdentity = UserIdentity;
		dataSetSessionBlock.Data = dataSet;
		DataSetSessionBlock graph = dataSetSessionBlock;
		IFormatter formatter = new BinaryFormatter();
		byte[] serializedData = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			formatter.Serialize(memoryStream, graph);
			serializedData = memoryStream.ToArray();
		}
		CustomSessionState.UpdateData(stateKey, serializedData);
		serializedData = null;
	}
}
