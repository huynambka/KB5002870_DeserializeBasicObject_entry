using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

internal class SmtStateMap
{
	private const string Nmspace = "Microsoft.SharePoint.Publishing.Internal.States.";

	public const string SuperStateStructure = "Structure";

	public const string ContainerState = "SmtContainerState";

	public const string ListItemState = "SmtListItemState";

	public const string DocLibItemState = "SmtDocLibItemState";

	public const string SecondaryStateViewRelatedSource = "SmtViewRelatedSource";

	public const string SuperStateViewRelated = "ViewRelated";

	public const string SuperStateQueryResults = "QueryResults";

	public const string ViewRelatedState = "SmtViewRelatedState";

	public const string QueryResultsState = "SmtReportsState";

	public const string SuperStateAssetPicker = "AssetPicker";

	public const string AssetPickerPictureState = "AssetPickerPictureState";

	public const string AssetPickerDetailState = "AssetPickerDetailState";

	public const string AssetPickerContainerState = "AssetPickerContainerState";

	public const string LroInfoDefaultState = "LroInfoDefaultState";

	private bool isInitialized;

	private string xmlDefinition;

	private Hashtable mappedStates;

	private static Dictionary<string, SmtStateMap> stateMaps = new Dictionary<string, SmtStateMap>();

	private static string[] xmlStateMaps = new string[4] { "<states mapname=\"Structure\"><state start=\"true\" name=\"SmtContainerState\">SmtItemState,SmtDocLibItemState,SmtReportsState,LroInfoDefaultState,ObjectListErrorInfoState</state><state name=\"SmtListItemState\">SmtContainerState,SmtDocLibItemState,SmtReportsState,ObjectListErrorInfoState</state><state name=\"SmtDocLibItemState\">SmtContainerState,SmtItemState,SmtViewRelatedState,SmtReportsState,ObjectListErrorInfoState</state><state name=\"SmtReportsState\">SmtContainerState,SmtItemState,SmtViewRelatedState,SmtDocLibItemState</state><state name=\"LroInfoDefaultState\">SmtContainerState,SmtItemState,SmtViewRelatedState,SmtDocLibItemState,SmtReportsState</state><state name=\"SmtViewRelatedState\">SmtStopState</state><state name=\"ObjectListErrorInfoState\">SmtItemState,SmtDocLibItemState,SmtReportsState</state></states>", "<states mapname=\"ViewRelated\"><state start=\"true\" name=\"SmtViewRelatedState\">SmtStopState</state></states>", "<states mapname=\"AssetPicker\"><state start=\"true\" name=\"AssetPickerDetailState\">AssetPickerPictureState,AssetPickerContainerState</state><state name=\"AssetPickerPictureState\">AssetPickerDetailState,AssetPickerContainerState</state><state name=\"AssetPickerContainerState\">AssetPickerDetailState,AssetPickerPictureState</state><state name=\"ObjectListErrorInfoState\">AssetPickerPictureState,AssetPickerContainerState,AssetPickerDetailState</state></states>", "<states mapname=\"QueryResults\"><state start=\"true\" name=\"SmtReportsState\">SmtStopState</state></states>" };

	private string currentState;

	public bool Initialized
	{
		get
		{
			return isInitialized;
		}
		set
		{
			isInitialized = value;
		}
	}

	internal SmtState this[string stateName]
	{
		get
		{
			lock (mappedStates)
			{
				return (mappedStates != null) ? ((SmtState)mappedStates[stateName]) : null;
			}
		}
	}

	private string CurrentState
	{
		set
		{
			if (!string.IsNullOrEmpty(currentState) && !currentState.Equals(value))
			{
				SmtState smtState = (SmtState)mappedStates[currentState];
				if (smtState == null)
				{
					throw new InvalidOperationException(Resources.GetFormattedString("CannotMapCurrentState", currentState));
				}
				string[] nextPossible = smtState.NextPossible;
				foreach (string text in nextPossible)
				{
					if (value == text)
					{
						currentState = value;
						break;
					}
				}
			}
			else
			{
				currentState = value;
			}
		}
	}

	public static SmtStateMap GetStateMap(string superstate)
	{
		SmtStateMap smtStateMap = null;
		string text = null;
		uint num = 0u;
		switch (superstate)
		{
		case "ViewRelated":
			text = superstate;
			num = 1u;
			break;
		case "AssetPicker":
			text = superstate;
			num = 2u;
			break;
		case "QueryResults":
			text = superstate;
			num = 3u;
			break;
		default:
			text = "Structure";
			num = 0u;
			break;
		}
		lock (stateMaps)
		{
			if (stateMaps.ContainsKey(text))
			{
				smtStateMap = stateMaps[text];
			}
			else
			{
				smtStateMap = new SmtStateMap(xmlStateMaps[num]);
				stateMaps.Add(text, smtStateMap);
			}
		}
		return smtStateMap;
	}

	private SmtStateMap(string xmlMapDefinition)
	{
		xmlDefinition = xmlMapDefinition;
		Initialize(xmlDefinition);
	}

	private bool Initialize(string xmlString)
	{
		char[] separator = new char[1] { ',' };
		string text = string.Empty;
		string text2 = string.Empty;
		uint num = 0u;
		SmtState smtState = null;
		if (!Initialized)
		{
			mappedStates = new Hashtable();
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlString));
			try
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.Normalization = true;
				while (xmlTextReader.Read())
				{
					switch (xmlTextReader.NodeType)
					{
					case XmlNodeType.Element:
						if (xmlTextReader.LocalName.Equals("state"))
						{
							text = xmlTextReader.GetAttribute("name");
							if (xmlTextReader.GetAttribute("start") == "true")
							{
								CurrentState = text;
							}
						}
						else if (!xmlTextReader.LocalName.Equals("states"))
						{
						}
						break;
					case XmlNodeType.Text:
						text2 = xmlTextReader.ReadString();
						break;
					}
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						smtState = MakeStateObject("Microsoft.SharePoint.Publishing.Internal.States." + text);
						if (smtState != null)
						{
							smtState.Initialize(text, text2.Split(separator));
							mappedStates.Add(text, smtState);
							num = checked(num + 1);
							Initialized = true;
						}
						text = string.Empty;
						text2 = string.Empty;
					}
				}
			}
			finally
			{
				xmlTextReader.Close();
			}
		}
		return Initialized;
	}

	public static string DetermineState(SMObjectList objlist)
	{
		CommonUtilities.ConfirmNotNull(objlist, "objlist");
		return objlist.Purpose switch
		{
			"Structure" => DetermineStructureSubState(objlist), 
			"ViewRelated" => DetermineViewRelatedSubState(), 
			"AssetPicker" => DetermineAssetPickerSubState(objlist), 
			"QueryResults" => DetermineReportsSubState(), 
			_ => DetermineStructureSubState(objlist), 
		};
	}

	private static string DetermineStructureSubState(SMObjectList objlist)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		string empty = string.Empty;
		ULS.SendTraceTag(846674283u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "StateMap.DetermineState - begin: state='{0}'", empty);
		if (objlist.IsReportsViewSelected)
		{
			return "SmtReportsState";
		}
		if (objlist.IsErrorReportingState)
		{
			return "LroInfoDefaultState";
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(objlist.SiteContext, objlist.SmtContext);
		empty = ((objlist.SmtContext == null || objlist.SmtContext.Length == 0) ? string.Empty : ((!objectSerializer.IsContainer && objectSerializer.Type != "SPListItem") ? string.Empty : (("SPList" == objectSerializer.Type) ? (((int)objectSerializer.List.BaseType != 1) ? "SmtListItemState" : "SmtDocLibItemState") : (("SPFolder" == objectSerializer.Type) ? ((ObjectSerializer.IsUserFolder(objectSerializer.Folder) && !objectSerializer.Folder.ContainingDocumentLibrary.Equals(Guid.Empty)) ? "SmtDocLibItemState" : ((!ObjectSerializer.IsUserFolder(objectSerializer.Folder) || !objectSerializer.Folder.ContainingDocumentLibrary.Equals(Guid.Empty)) ? "SmtContainerState" : "SmtListItemState")) : ((!("SPListItem" == objectSerializer.Type)) ? "SmtContainerState" : "SmtViewRelatedState")))));
		if (objlist.IsParentPageInRelatedMode)
		{
			objlist.SecondaryPurpose = "SmtViewRelatedSource";
		}
		ULS.SendTraceTag(846674284u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "StateMap.DetermineState - end: state='{0}'", empty);
		return empty;
	}

	private static string DetermineViewRelatedSubState()
	{
		return "SmtViewRelatedState";
	}

	private static string DetermineReportsSubState()
	{
		return "SmtReportsState";
	}

	private static string DetermineAssetPickerSubState(SMObjectList objlist)
	{
		string text = DetermineStructureSubState(objlist);
		ULS.SendTraceTag(862073706u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "StateMap.DetermineAssetPickerSubState - StructureSubState='{0}'", text);
		string empty = string.Empty;
		if (string.IsNullOrEmpty(objlist.ListViewName) && string.IsNullOrEmpty(objlist.ExplicitViewName))
		{
			objlist.ExplicitViewName = Microsoft.SharePoint.Publishing.Internal.States.AssetPickerPictureState.DefaultPickerView(HttpContext.Current);
		}
		empty = (("SmtContainerState" == text) ? "AssetPickerContainerState" : ((!("SmtDocLibItemState" == text) || !("AssetPickerThumbnailsExplicitView" == objlist.ExplicitViewName)) ? "AssetPickerDetailState" : "AssetPickerPictureState"));
		ULS.SendTraceTag(862073707u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "StateMap.DetermineAssetPickerSubState - Determined state='{0}'", empty);
		return empty;
	}

	private static SmtState MakeStateObject(string typeName)
	{
		SmtState result = null;
		Type type = null;
		try
		{
			type = Type.GetType(typeName);
		}
		catch (FileLoadException)
		{
		}
		if (type == null || !type.IsSubclassOf(typeof(SmtState)))
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			Type[] array = null;
			try
			{
				array = executingAssembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex2)
			{
				array = ex2.Types;
			}
			Type[] array2 = new Type[1] { typeof(string) };
			Type[] array3 = array;
			foreach (Type type2 in array3)
			{
				if (!(type2 == null) && type2.ToString().Equals(typeName))
				{
					ConstructorInfo constructor = type2.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
					if (constructor != null)
					{
						result = (SmtState)constructor.Invoke(BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
					}
				}
			}
		}
		else
		{
			ConstructorInfo constructor2 = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
			if (constructor2 != null)
			{
				result = (SmtState)constructor2.Invoke(BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
			}
		}
		return result;
	}
}
