using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class AjaxRenderRequest
{
	private static class ConsumerConnectionPointList
	{
		public static ConsumerConnectionPoint Find(List<ConsumerConnectionPoint> list, Type controlType, string connectionPointId)
		{
			return list.Find((ConsumerConnectionPoint point) => point.ControlType == controlType && point.ID == connectionPointId);
		}
	}

	private static class ProviderConnectionPointList
	{
		public static ProviderConnectionPoint Find(List<ProviderConnectionPoint> list, Type controlType, string connectionPointId)
		{
			return list.Find((ProviderConnectionPoint point) => point.ControlType == controlType && point.ID == connectionPointId);
		}
	}

	private static class ProviderWebPartList
	{
		public static WebPart Find(IEnumerable<WebPart> providerWebPartList, string webPartId)
		{
			List<WebPart> list = new List<WebPart>(providerWebPartList);
			return list.Find((WebPart webPart) => webPart.ID == webPartId);
		}
	}

	private static class WebPartTransformerList
	{
		public static WebPartTransformer Find(List<WebPartTransformer> list, string transformerId)
		{
			return list.Find(delegate(WebPartTransformer t)
			{
				IClientConnectableTransformer clientConnectableTransformer = (IClientConnectableTransformer)t;
				return clientConnectableTransformer.ID == transformerId;
			});
		}
	}

	private readonly IList<ClientConnectionRecord> _connectionRecords;

	private readonly IList<ClientTransformerRecord> _transformerRecords;

	private readonly IList<ClientParameterRecord> _parameterRecords;

	private readonly IList<ClientProviderRecord> _providerRecords;

	private readonly ClientConsumerRecord _consumerRecord;

	private readonly Unit _width = Unit.Empty;

	private readonly Unit _height = Unit.Empty;

	private IList<ClientConnectionRecord> ConnectionRecords => _connectionRecords;

	private IList<ClientTransformerRecord> TransformerRecords => _transformerRecords;

	private IList<ClientParameterRecord> ParameterRecords => _parameterRecords;

	private Unit Width => _width;

	private Unit Height => _height;

	private IList<ClientProviderRecord> ProviderRecords => _providerRecords;

	private ClientConsumerRecord ConsumerRecord => _consumerRecord;

	public static void UpdateProviderSelections(ProviderUserSelectionsUpdateRecord providerSelectionsUpdateRecord)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		ClientProviderRecord providerRecord = providerSelectionsUpdateRecord.ProviderRecord;
		Type type = Type.GetType(providerRecord.AssemblyQualifiedName);
		if (type == null || !typeof(WebPart).IsAssignableFrom(type))
		{
			string text = string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Ajax_InvalidProviderWebPartAssemblyName"), new object[1] { providerRecord.AssemblyQualifiedName });
			throw new BpmException(text, (ErrorCode)21207);
		}
		if (!typeof(IClientConnectable).IsAssignableFrom(type))
		{
			string text2 = string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Ajax_ProviderWebPartNotClientConnectable"), new object[1] { providerRecord.AssemblyQualifiedName });
			throw new BpmException(text2, (ErrorCode)21208);
		}
		if (!typeof(IApplyAbleFilter).IsAssignableFrom(type))
		{
			string text3 = string.Format(CultureInfo.CurrentCulture, WebControlsResources.GetString("Ajax_ProviderWebPartNotApplyable"), new object[1] { providerRecord.AssemblyQualifiedName });
			throw new BpmException(text3, (ErrorCode)21214);
		}
		WebPart webPart = (WebPart)Activator.CreateInstance(type);
		IClientConnectable val = (IClientConnectable)webPart;
		IApplyAbleFilter applyAbleFilter = (IApplyAbleFilter)webPart;
		providerSelectionsUpdateRecord.Validate();
		if (providerSelectionsUpdateRecord.ParameterRecord.ProviderId != providerRecord.Id)
		{
			throw new BpmException(WebControlsResources.GetString("Ajax_InvalidProviderUserSelectionsUpdateRecord"), (ErrorCode)21215);
		}
		val.Initialize(providerRecord.Id, providerRecord.ClientId, providerRecord.Configuration);
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		dictionary.Add(providerSelectionsUpdateRecord.ParameterRecord.Name, providerSelectionsUpdateRecord.ParameterRecord.Selections);
		val.LoadProviderSelections(dictionary);
		applyAbleFilter.SaveCurrentChoicesAsPersonalized();
	}

	public AjaxRenderRequest(AjaxRenderRequestRecord record)
	{
		record.Validate();
		_connectionRecords = record.ConnectionRecords;
		_transformerRecords = record.TransformerRecords;
		_parameterRecords = record.ParameterRecords;
		_providerRecords = record.ProviderRecords;
		_consumerRecord = record.ConsumerRecord;
		if (!string.IsNullOrEmpty(_consumerRecord.Height) && string.Compare(_consumerRecord.Height, "auto", StringComparison.OrdinalIgnoreCase) != 0)
		{
			try
			{
				_height = new Unit(_consumerRecord.Height, CultureInfo.InvariantCulture);
			}
			catch (ArgumentOutOfRangeException)
			{
				_height = new Unit(32767);
			}
		}
		if (!string.IsNullOrEmpty(_consumerRecord.Width) && string.Compare(_consumerRecord.Width, "auto", StringComparison.OrdinalIgnoreCase) != 0)
		{
			try
			{
				_width = new Unit(_consumerRecord.Width, CultureInfo.InvariantCulture);
			}
			catch (ArgumentOutOfRangeException)
			{
				_width = new Unit(32767);
			}
		}
	}

	public IClientConnectable CreateConsumer()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		WebPart webPart = CreateConsumerWebPart(ConsumerRecord);
		IList<WebPart> list = CreateProviderWebParts(ProviderRecords, ParameterRecords);
		ActivateConnections(webPart, list, ConnectionRecords, TransformerRecords);
		foreach (WebPart item in list)
		{
			IClientConnectable val = (IClientConnectable)item;
			val.OnInitProvider();
		}
		IClientConnectable val2 = (IClientConnectable)webPart;
		val2.OnInitContent();
		val2.OnPreRenderContent();
		return val2;
	}

	private static WebPart CreateConsumerWebPart(ClientConsumerRecord consumerRecord)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		Type type = Type.GetType(consumerRecord.AssemblyQualifiedName);
		if (type == null || !typeof(WebPart).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.InvalidConsumerWebPartAssemblyName(consumerRecord.AssemblyQualifiedName);
		}
		if (!typeof(IClientConnectable).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.ConsumerWebPartNotClientConnectable(consumerRecord.AssemblyQualifiedName);
		}
		WebPart webPart = (WebPart)Activator.CreateInstance(type);
		IClientConnectable val = (IClientConnectable)webPart;
		val.Initialize(consumerRecord.Id, consumerRecord.ClientId, consumerRecord.Configuration);
		val.LoadClientViewState((Dictionary<string, string>)(object)consumerRecord.ViewState);
		val.LoadLegacyFilterSelections(consumerRecord.ConsumerInputs);
		val.InUseProviderParameterNames.Clear();
		val.InUseProviderParameterNames.AddRange(consumerRecord.InUseProviderParameterNames);
		if (((Dictionary<string, List<string>>)(object)consumerRecord.ProviderSelections).Count > 0)
		{
			val.LoadProviderSelections((Dictionary<string, List<string>>)(object)consumerRecord.ProviderSelections);
		}
		return webPart;
	}

	private static void ActivateConnections(Control consumerWebPart, IEnumerable<WebPart> providerWebPartList, IEnumerable<ClientConnectionRecord> connectionRecords, IEnumerable<ClientTransformerRecord> transformerRecords)
	{
		List<WebPartTransformer> list = new List<WebPartTransformer>();
		foreach (ClientTransformerRecord transformerRecord in transformerRecords)
		{
			list.Add(CreateTransformer(transformerRecord));
		}
		List<ConsumerConnectionPoint> consumerConnectionPoints = new List<ConsumerConnectionPoint>();
		List<ProviderConnectionPoint> providerConnectionPoints = new List<ProviderConnectionPoint>();
		foreach (ClientConnectionRecord connectionRecord in connectionRecords)
		{
			WebPart webPart = ProviderWebPartList.Find(providerWebPartList, connectionRecord.ProviderId);
			ProviderConnectionPoint providerConnectionPoint = GetProviderConnectionPoint(webPart, connectionRecord.ProviderConnectionPointId, providerConnectionPoints);
			ConsumerConnectionPoint consumerConnectionPoint = GetConsumerConnectionPoint(consumerWebPart, connectionRecord.ConsumerConnectionPointId, consumerConnectionPoints);
			if (connectionRecord.TransformerId.Length > 0)
			{
				WebPartTransformer webPartTransformer = WebPartTransformerList.Find(list, connectionRecord.TransformerId);
				object providerData = providerConnectionPoint.GetObject(ToControl(webPart));
				object data = webPartTransformer.Transform(providerData);
				consumerConnectionPoint.SetObject(ToControl(consumerWebPart), data);
			}
			else
			{
				object data2 = providerConnectionPoint.GetObject(ToControl(webPart));
				consumerConnectionPoint.SetObject(ToControl(consumerWebPart), data2);
			}
		}
	}

	private static IList<WebPart> CreateProviderWebParts(IEnumerable<ClientProviderRecord> providerRecords, IEnumerable<ClientParameterRecord> parameterRecords)
	{
		List<WebPart> list = new List<WebPart>();
		foreach (ClientProviderRecord providerRecord in providerRecords)
		{
			WebPart item = CreateProviderWebPart(providerRecord, parameterRecords);
			list.Add(item);
		}
		return list;
	}

	private static ConsumerConnectionPoint GetConsumerConnectionPoint(Control webPart, string connectionPointId, List<ConsumerConnectionPoint> consumerConnectionPoints)
	{
		Type type = ToControl(webPart).GetType();
		ConsumerConnectionPoint consumerConnectionPoint = ConsumerConnectionPointList.Find(consumerConnectionPoints, type, connectionPointId);
		if (consumerConnectionPoint == null)
		{
			consumerConnectionPoint = CreateConsumerConnectionPoint(type, connectionPointId);
			consumerConnectionPoints.Add(consumerConnectionPoint);
		}
		return consumerConnectionPoint;
	}

	private static ProviderConnectionPoint GetProviderConnectionPoint(Control webPart, string connectionPointId, List<ProviderConnectionPoint> providerConnectionPoints)
	{
		Type type = ToControl(webPart).GetType();
		ProviderConnectionPoint providerConnectionPoint = ProviderConnectionPointList.Find(providerConnectionPoints, type, connectionPointId);
		if (providerConnectionPoint == null)
		{
			providerConnectionPoint = CreateProviderConnectionPoint(type, connectionPointId);
			providerConnectionPoints.Add(providerConnectionPoint);
		}
		return providerConnectionPoint;
	}

	private static ConsumerConnectionPoint CreateConsumerConnectionPoint(Type controlType, string connectionPointId)
	{
		ConsumerConnectionPoint consumerConnectionPoint = null;
		MethodInfo[] methods = controlType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			ConnectionConsumerAttribute[] array2 = (ConnectionConsumerAttribute[])methodInfo.GetCustomAttributes(typeof(ConnectionConsumerAttribute), inherit: true);
			if (array2.Length != 1)
			{
				continue;
			}
			ConnectionConsumerAttribute connectionConsumerAttribute = array2[0];
			ParameterInfo[] parameters = methodInfo.GetParameters();
			Type type = null;
			if (parameters.Length == 1)
			{
				type = parameters[0].ParameterType;
			}
			if (!methodInfo.IsPublic || methodInfo.ReturnType != typeof(void) || type == null)
			{
				throw AjaxRenderExceptionCreator.InvalidConsumerConnectionPointSignature(methodInfo.Name, controlType.FullName);
			}
			if (connectionConsumerAttribute.ID == connectionPointId)
			{
				if (connectionConsumerAttribute.ConnectionPointType != null)
				{
					object[] args = new object[6] { methodInfo, type, controlType, connectionConsumerAttribute.DisplayName, connectionConsumerAttribute.ID, connectionConsumerAttribute.AllowsMultipleConnections };
					consumerConnectionPoint = (ConsumerConnectionPoint)Activator.CreateInstance(connectionConsumerAttribute.ConnectionPointType, args);
				}
				else
				{
					consumerConnectionPoint = new ConsumerConnectionPoint(methodInfo, type, controlType, connectionConsumerAttribute.DisplayName, connectionConsumerAttribute.ID, connectionConsumerAttribute.AllowsMultipleConnections);
				}
				break;
			}
		}
		if (consumerConnectionPoint == null)
		{
			throw AjaxRenderExceptionCreator.MissingConsumerConnectionPoint(controlType.FullName);
		}
		return consumerConnectionPoint;
	}

	private static ProviderConnectionPoint CreateProviderConnectionPoint(Type controlType, string connectionPointId)
	{
		ProviderConnectionPoint providerConnectionPoint = null;
		MethodInfo[] methods = controlType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			ConnectionProviderAttribute[] array2 = (ConnectionProviderAttribute[])methodInfo.GetCustomAttributes(typeof(ConnectionProviderAttribute), inherit: true);
			if (array2.Length != 1)
			{
				continue;
			}
			ConnectionProviderAttribute connectionProviderAttribute = array2[0];
			Type returnType = methodInfo.ReturnType;
			if (!methodInfo.IsPublic || returnType == typeof(void) || methodInfo.GetParameters().Length != 0)
			{
				throw AjaxRenderExceptionCreator.InvalidProviderConnectionPointSignature(methodInfo.Name, controlType.FullName);
			}
			if (connectionProviderAttribute.ID == connectionPointId)
			{
				if (connectionProviderAttribute.ConnectionPointType != null)
				{
					object[] args = new object[6] { methodInfo, returnType, controlType, connectionProviderAttribute.DisplayName, connectionProviderAttribute.ID, connectionProviderAttribute.AllowsMultipleConnections };
					providerConnectionPoint = (ProviderConnectionPoint)Activator.CreateInstance(connectionProviderAttribute.ConnectionPointType, args);
				}
				else
				{
					providerConnectionPoint = new ProviderConnectionPoint(methodInfo, returnType, controlType, connectionProviderAttribute.DisplayName, connectionProviderAttribute.ID, connectionProviderAttribute.AllowsMultipleConnections);
				}
				break;
			}
		}
		if (providerConnectionPoint == null)
		{
			throw AjaxRenderExceptionCreator.MissingProviderConnectionPoint(controlType.FullName);
		}
		return providerConnectionPoint;
	}

	private static WebPart CreateProviderWebPart(ClientProviderRecord providerRecord, IEnumerable<ClientParameterRecord> parameterRecords)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		Type type = Type.GetType(providerRecord.AssemblyQualifiedName);
		if (type == null || !typeof(WebPart).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.InvalidProviderWebPartAssemblyName(providerRecord.AssemblyQualifiedName);
		}
		if (!typeof(IClientConnectable).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.ProviderWebPartNotClientConnectable(providerRecord.AssemblyQualifiedName);
		}
		WebPart webPart = (WebPart)Activator.CreateInstance(type);
		IClientConnectable val = (IClientConnectable)webPart;
		val.Initialize(providerRecord.Id, providerRecord.ClientId, providerRecord.Configuration);
		val.LoadClientViewState((Dictionary<string, string>)(object)providerRecord.ViewState);
		val.LoadLegacyFilterSelections(providerRecord.ConsumerInputs);
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (ClientParameterRecord parameterRecord in parameterRecords)
		{
			if (parameterRecord.ProviderId == val.ID)
			{
				dictionary.Add(parameterRecord.Name, parameterRecord.Selections);
			}
		}
		val.LoadProviderSelections(dictionary);
		return webPart;
	}

	private static WebPartTransformer CreateTransformer(ClientTransformerRecord record)
	{
		Type type = Type.GetType(record.AssemblyQualifiedName);
		if (type == null || !typeof(WebPartTransformer).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.InvalidTransformerControlAssemblyName(record.AssemblyQualifiedName);
		}
		if (!typeof(IClientConnectableTransformer).IsAssignableFrom(type))
		{
			throw AjaxRenderExceptionCreator.TransformerControlNotClientConnectable(record.AssemblyQualifiedName);
		}
		WebPartTransformer webPartTransformer = (WebPartTransformer)Activator.CreateInstance(type);
		IClientConnectableTransformer clientConnectableTransformer = (IClientConnectableTransformer)webPartTransformer;
		clientConnectableTransformer.ID = record.Id;
		clientConnectableTransformer.LoadConfiguration(record.Configuration);
		return webPartTransformer;
	}

	private static Control ToControl(Control webPart)
	{
		if (!(webPart is GenericWebPart { ChildControl: var childControl }))
		{
			return webPart;
		}
		if (childControl == null)
		{
			throw AjaxRenderExceptionCreator.GenericWebPartChildControlIsNull();
		}
		return childControl;
	}

	public AjaxRenderResultRecord Render()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string requestConsumerViewStateJson = javaScriptSerializer.Serialize(ConsumerRecord.ViewState);
		IClientConnectable val = CreateConsumer();
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		StringBuilder stringBuilder2 = new StringBuilder();
		StringWriter stringWriter = new StringWriter(stringBuilder2, CultureInfo.InvariantCulture);
		string htmlDomElementId = default(string);
		val.RenderContent(htmlTextWriter, stringWriter, Height, Width, ref htmlDomElementId);
		return new AjaxRenderResultRecord(stringBuilder.ToString(), htmlDomElementId, stringBuilder2.ToString(), ResultConsumerInputs(val), ResultViewStateJson(val, requestConsumerViewStateJson));
	}

	private string ResultConsumerInputs(IClientConnectable consumer)
	{
		if (ProviderRecords.Count == 0)
		{
			return string.Empty;
		}
		return consumer.SerializeLegacyFilterSelectionsToJson();
	}

	private static string ResultViewStateJson(IClientConnectable consumer, string requestConsumerViewStateJson)
	{
		string text = new JavaScriptSerializer().Serialize(consumer.SaveClientViewState());
		if (requestConsumerViewStateJson != text)
		{
			return text;
		}
		return string.Empty;
	}
}
