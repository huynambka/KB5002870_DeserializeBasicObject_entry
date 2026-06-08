using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class SharepointFlowSsaConfiguration
{
	private readonly Guid _ssaId;

	private ConcurrentDictionary<Guid, ResultTypeCalculator> _calculators;

	private static Guid _sharepointSource = Guid.Parse("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

	private DateTime _configurationUpdatedSince;

	private ManagedPropertyCollection managedProperties;

	public SearchServiceApplication SearchApp => SearchServiceApplication.GetApplication(_ssaId);

	public SharepointFlowSsaConfiguration(Guid ssaId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		_ssaId = ssaId;
		_calculators = new ConcurrentDictionary<Guid, ResultTypeCalculator>();
		try
		{
			Schema val = new Schema(SearchServiceApplication.GetApplication(_ssaId), true);
			managedProperties = val.AllManagedProperties;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955663u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception while reading all managed properties from schema for SSA {0}: {1}", ssaId.ToString(), Logs.ExceptionInfo(ex));
			throw;
		}
		_configurationUpdatedSince = DateTime.UtcNow;
	}

	public ResultTypeCalculator GetResultTypeCalculator(Guid tenantId)
	{
		ResultTypeCalculator calculator;
		return ((ExpressionBaseCompatibleRec<int>)(object)_calculators.GetOrAdd(tenantId, delegate(Guid id)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			calculator = new ResultTypeCalculator(delegate(string field)
			{
				//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ed: Invalid comparison between Unknown and I4
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Invalid comparison between Unknown and I4
				//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00fe: Invalid comparison between Unknown and I4
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Invalid comparison between Unknown and I4
				//IL_0109: Unknown result type (might be due to invalid IL or missing references)
				//IL_010f: Invalid comparison between Unknown and I4
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Invalid comparison between Unknown and I4
				//IL_011a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0120: Invalid comparison between Unknown and I4
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Invalid comparison between Unknown and I4
				//IL_012b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0131: Invalid comparison between Unknown and I4
				//IL_009c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Invalid comparison between Unknown and I4
				//IL_013c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0142: Invalid comparison between Unknown and I4
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bb: Invalid comparison between Unknown and I4
				//IL_014d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0153: Invalid comparison between Unknown and I4
				//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Invalid comparison between Unknown and I4
				ITypeDescriptor result = null;
				ManagedProperty val2 = null;
				if (managedProperties.Contains(field))
				{
					val2 = managedProperties[field];
					if (val2.HasMultipleValues)
					{
						if ((int)val2.ManagedType == 1)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType);
						}
						else if ((int)val2.ManagedType == 2)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.Int64Type);
						}
						else if ((int)val2.ManagedType == 7)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DoubleType);
						}
						else if ((int)val2.ManagedType == 3)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DecimalType);
						}
						else if ((int)val2.ManagedType == 4)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.DateTimeType);
						}
						else if ((int)val2.ManagedType == 5)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BooleanType);
						}
						else if ((int)val2.ManagedType == 6)
						{
							result = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType);
						}
					}
					else if ((int)val2.ManagedType == 1)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.StringType;
					}
					else if ((int)val2.ManagedType == 2)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.Int64Type;
					}
					else if ((int)val2.ManagedType == 7)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.DoubleType;
					}
					else if ((int)val2.ManagedType == 3)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.DecimalType;
					}
					else if ((int)val2.ManagedType == 4)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.DateTimeType;
					}
					else if ((int)val2.ManagedType == 5)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;
					}
					else if ((int)val2.ManagedType == 6)
					{
						result = (ITypeDescriptor)(object)BuiltInTypes.BlobType;
					}
				}
				return result;
			});
			List<ResultTypeCalculator.RuleItemRec> list = new List<ResultTypeCalculator.RuleItemRec>();
			SearchObjectOwner val = new SearchObjectOwner(Guid.Empty, Guid.Empty, id, Guid.Empty);
			ICollection<ResultItemType> resultItemTypes;
			try
			{
				SearchServiceApplication application = SearchServiceApplication.GetApplication(_ssaId);
				resultItemTypes = application.GetResultItemTypes((int?)null, (Guid?)null, val, false, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1955664u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception while reading result item types from the SSA for tenantId {0}: {1}", id.ToString(), Logs.ExceptionInfo(ex));
				throw;
			}
			foreach (ResultItemType item2 in resultItemTypes)
			{
				_ = item2.SourceID;
				if ((!(item2.SourceID != _sharepointSource) || !(item2.SourceID != Guid.Empty)) && item2.LogForQueryRules)
				{
					ResultTypeCalculator.RuleItemRec item = new ResultTypeCalculator.RuleItemRec(item2.ID, null, item2.Rules.ToExpression(), item2.LogForQueryRules);
					list.Add(item);
				}
			}
			try
			{
				calculator.Compile(list);
			}
			catch (Exception ex2)
			{
				calculator = null;
				ULS.SendTraceTag(1955665u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception while compiling result type rules for tenant {0}: {1}", id.ToString(), Logs.ExceptionInfo(ex2));
				throw;
			}
			return calculator;
		})).CreateWorker() as ResultTypeCalculator;
	}

	internal static SharepointFlowSsaConfiguration CreateSsaConfiguration(Guid id)
	{
		SearchServiceApplication val = null;
		try
		{
			val = SearchServiceApplication.GetApplicationByName(id.ToString());
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1955666u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Received null SSA for ID {0} from GetApplicationByName.", id);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1955667u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception while initializing SharePoint flow configuration component for search application {0}: {1}", id, Logs.ExceptionInfo(ex));
			throw;
		}
		return new SharepointFlowSsaConfiguration(((SPPersistedObject)(object)val == (SPPersistedObject)null) ? id : ((SPPersistedObject)val).Id);
	}

	internal void CheckResultTypesChanged()
	{
		try
		{
			SearchServiceApplication application = SearchServiceApplication.GetApplication(_ssaId);
			DateTime configurationUpdatedSince = default(DateTime);
			if (application.IsAnyResultItemTypeChanged(_configurationUpdatedSince, ref configurationUpdatedSince))
			{
				_configurationUpdatedSince = configurationUpdatedSince;
				_calculators.Clear();
			}
		}
		catch (Exception)
		{
		}
	}
}
