using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal class SecurityTrimmerSetup
{
	internal struct TrimmerData
	{
		public int Id { get; set; }

		public ISecurityTrimmerPre TrimmerPre { get; set; }

		public ISecurityTrimmerPost TrimmerPost { get; set; }

		public ISecurityTrimmer2 Trimmer2 { get; set; }

		public NameValueCollection Properties { get; set; }
	}

	private static string componentName = typeof(SecurityTrimmerSetup).FullName;

	internal static void AddPreviousValue(IRecord r, StringBuilder values, int outputFieldPos)
	{
		IField obj = ((IFieldTuple)r)[outputFieldPos];
		IStringField val = (IStringField)(object)((obj is IStringField) ? obj : null);
		if (val == null)
		{
			return;
		}
		string stringValue = val.StringValue;
		if (!string.IsNullOrEmpty(stringValue))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2199827u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Previous value was " + stringValue);
			}
			values.Append(stringValue).Append(' ');
		}
	}

	internal static TrimmerData[] SetupTrimmers(bool setupPreTrimmers, ISearchServiceApplicationAccessor ssaAccessor)
	{
		return SetupTrimmers(setupPreTrimmers, ssaAccessor, Guid.Empty, enableDynamicGroups: false, null);
	}

	internal static ISearchServiceApplicationAccessor SsaAccessorCreator(Guid ssaId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return (ISearchServiceApplicationAccessor)new SearchServiceApplicationAccessor(SearchServiceApplication.GetApplication(ssaId));
	}

	internal static TrimmerData[] SetupTrimmers(bool setupPreTrimmers, ISearchServiceApplicationAccessor ssaAccessor, Guid siteSubscriptionId, bool enableDynamicGroups, IList<Guid?> unifiedGroupIds)
	{
		if (ssaAccessor.isNullSsa())
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1667));
		}
		if (ssaAccessor.PluggableSecurityTrimmerIds == null)
		{
			return null;
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(ssaAccessor.SearchServiceApplicationId);
		int[] array = ssaAccessor.PluggableSecurityTrimmerIds.ToArray();
		string[] array2 = application.PluggableSecurityTrimmerTypeNames.ToArray();
		string[] array3 = application.PluggableSecurityTrimmerProperties.ToArray();
		bool[] array4 = application.PluggableSecurityTrimmerIsPrePhase.ToArray();
		if (array.Length != array3.Length && array.Length != array2.Length)
		{
			ULS.SendTraceTag(2199828u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : " + string.Format("Failed. Found {1} {0}-security trimmer types, found {2} pre-security trimmer properties. ID count is {3}. All of these must be equal.", setupPreTrimmers ? "PRE" : "POST", array2.Length, array3.Length, array.Length));
			return null;
		}
		ULS.SendTraceTag(25261969u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: Initializing security trimmers ({1}) for SSA ID={2}", new object[3]
		{
			componentName,
			setupPreTrimmers ? "pre" : "post",
			((SPPersistedObject)application).Id
		});
		HashSet<TrimmerData> hashSet = new HashSet<TrimmerData>();
		int num = 0;
		if (setupPreTrimmers && enableDynamicGroups)
		{
			SetupTrimmerPre(application, typeof(UnifiedGroupsPreInserter).AssemblyQualifiedName, new UnifiedGroupsPreInserter(siteSubscriptionId, unifiedGroupIds), -1, string.Empty, hashSet);
		}
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				string typeName = array2[i];
				string properties = array3[i];
				int trimId = array[i];
				object trimmerObj = Activator.CreateInstance(Type.GetType(typeName), nonPublic: true);
				if (array4[i] && setupPreTrimmers)
				{
					SetupTrimmerPre(application, typeName, trimmerObj, trimId, properties, hashSet);
					ULS.SendTraceTag(25261970u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: Successfully initialized pre-trimmer plugin for the type: {1}", new object[2]
					{
						componentName,
						array2[i]
					});
				}
				else if (!array4[i] && !setupPreTrimmers)
				{
					SetupTrimmerPost(application, typeName, trimmerObj, trimId, properties, hashSet);
					ULS.SendTraceTag(25261971u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: Successfully initialized post-trimmer plugin for the type: {1}", new object[2]
					{
						componentName,
						array2[i]
					});
				}
			}
			catch (ArgumentException)
			{
				num++;
				ULS.SendTraceTag(2199829u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Did not find the plugin for the type: " + array2[i]);
			}
			catch (Exception ex2)
			{
				num++;
				ULS.SendTraceTag(2199830u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Failed to setup trimmers for the trimmer type: " + array2[i] + ": " + ex2);
			}
		}
		if (num > 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1670));
		}
		TrimmerData[] array5 = null;
		if (hashSet.Count > 0)
		{
			array5 = new TrimmerData[hashSet.Count];
			hashSet.CopyTo(array5, 0);
		}
		ULS.SendTraceTag(25261972u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "{0}: Initialized {1} security trimmers ({2}) for SSA ID={3}", new object[4]
		{
			componentName,
			hashSet.Count,
			setupPreTrimmers ? "pre" : "post",
			((SPPersistedObject)application).Id
		});
		return array5;
	}

	private static void SetupTrimmerPre(SearchServiceApplication searchApplication, string typeName, object trimmerObj, int trimId, string properties, HashSet<TrimmerData> trimmers)
	{
		ISecurityTrimmerPre trimmer = GetTrimmer<ISecurityTrimmerPre>(trimmerObj, typeName);
		if (trimmer != null)
		{
			TrimmerData item = new TrimmerData
			{
				Id = trimId,
				TrimmerPre = trimmer,
				Properties = ExtractProperties(properties)
			};
			item.TrimmerPre.Initialize(item.Properties, searchApplication);
			trimmers.Add(item);
		}
	}

	private static void SetupTrimmerPost(SearchServiceApplication searchApplication, string typeName, object trimmerObj, int trimId, string properties, HashSet<TrimmerData> trimmers)
	{
		ISecurityTrimmerPost trimmer = GetTrimmer<ISecurityTrimmerPost>(trimmerObj, typeName);
		ISecurityTrimmer2 val = null;
		if (trimmer == null)
		{
			val = GetTrimmer<ISecurityTrimmer2>(trimmerObj, typeName);
		}
		if (val != null || trimmer != null)
		{
			TrimmerData item = new TrimmerData
			{
				Id = trimId,
				Trimmer2 = val,
				TrimmerPost = trimmer,
				Properties = ExtractProperties(properties)
			};
			if (trimmer != null)
			{
				item.TrimmerPost.Initialize(item.Properties, searchApplication);
			}
			else
			{
				item.Trimmer2.Initialize(item.Properties, searchApplication);
			}
			trimmers.Add(item);
		}
	}

	private static NameValueCollection ExtractProperties(string properties)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		string[] array = properties.Split(new char[1] { '~' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string name = array[i++];
			string value = array[i];
			nameValueCollection.Add(name, value);
		}
		return nameValueCollection;
	}

	private static T GetTrimmer<T>(object objHandle, string trimmerType) where T : class
	{
		T val = objHandle as T;
		if (val != null && !typeof(T).IsAssignableFrom(Type.GetType(trimmerType, throwOnError: false)) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199831u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, string.Concat(componentName, " : The security trimmer ", objHandle.GetType(), " is not of expected type: ", trimmerType));
		}
		return val;
	}
}
