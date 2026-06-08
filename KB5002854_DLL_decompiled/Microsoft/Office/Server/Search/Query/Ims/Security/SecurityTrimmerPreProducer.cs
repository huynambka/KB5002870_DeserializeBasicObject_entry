using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal class SecurityTrimmerPreProducer : TransformationBasedProducer<SecurityTrimmerPreOperator>
{
	private static string componentName = typeof(SecurityTrimmerPreProducer).FullName;

	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	private SecurityTrimmerSetup.TrimmerData[] trimmers;

	private IUpdateableRecord holder;

	private int searchAppIdFieldPos;

	private int tenantIdFieldPos;

	private int propertyBagFieldPos = -1;

	private int trimHitsAdjPst;

	private int trimHitsFieldPos = -1;

	private int outputFieldPos;

	public SecurityTrimmerPreProducer()
	{
		ssaFactoryMethod = SecurityTrimmerSetup.SsaAccessorCreator;
	}

	public SecurityTrimmerPreProducer(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		PopulateFields(record);
		Guid arg = Guid.Empty;
		IGuidField val = (IGuidField)((IFieldTuple)record)[searchAppIdFieldPos];
		if (val != null && !((IField)val).IsNull())
		{
			arg = val.GuidValue.GetValueOrDefault(Guid.Empty);
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199813u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : SearchApp field not found");
		}
		Guid siteSubscriptionId = Guid.Empty;
		IGuidField val2 = (IGuidField)((IFieldTuple)record)[tenantIdFieldPos];
		if (val2 != null && !((IField)val2).IsNull())
		{
			siteSubscriptionId = val2.GuidValue.GetValueOrDefault(Guid.Empty);
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(5280852u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : TenantId field not found");
		}
		bool enableDynamicGroups = false;
		IList<Guid?> unifiedGroupIds = null;
		if (propertyBagFieldPos >= 0)
		{
			IBucketField val3 = (IBucketField)((IFieldTuple)record)[propertyBagFieldPos];
			if (val3 != null && !((IField)val3).IsNull())
			{
				IField obj = val3["EnableDynamicGroups"];
				IBooleanField val4 = (IBooleanField)(object)((obj is IBooleanField) ? obj : null);
				if (val4 != null)
				{
					enableDynamicGroups = val4.BooleanValue;
				}
				IField val5 = val3["UnifiedGroupIds"];
				if (val5 == null)
				{
					ULS.SendTraceTag(5595729u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Group IDs field is null");
				}
				else
				{
					ULS.SendTraceTag(5595730u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "Group IDs field is of type {0}", new object[1] { ((object)val5).GetType().ToString() });
				}
				if (val5 is IListField<Guid?> val6)
				{
					unifiedGroupIds = val6.List;
				}
			}
		}
		if (outputFieldPos >= 0)
		{
			bool flag = false;
			ISearchServiceApplicationAccessor ssaAccessor = ssaFactoryMethod(arg);
			trimmers = SecurityTrimmerSetup.SetupTrimmers(setupPreTrimmers: true, ssaAccessor, siteSubscriptionId, enableDynamicGroups, unifiedGroupIds);
			flag = SecurityTrimmerSetup.SetupTrimmers(setupPreTrimmers: false, ssaAccessor) != null;
			UpdateTrimHits(record, flag);
			if (trimmers != null && trimmers.Length > 0)
			{
				HasTrimmers(record);
			}
			else
			{
				NoTrimmersPresent(record);
			}
		}
		SetMetaAndNextRecord(record);
	}

	protected override void Initialize(TransformationHandler handler)
	{
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		outputFieldPos = ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.OutputFieldName);
		searchAppIdFieldPos = ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.SearchApplicationIdFieldName);
		tenantIdFieldPos = ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.TenantIdFieldName);
		trimHitsFieldPos = ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.TrimHitsFieldName);
		if (((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.PropertyBagFieldName != null)
		{
			propertyBagFieldPos = ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.PropertyBagFieldName);
		}
		if (!int.TryParse(((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.TrimHitsPstAdjustment, out trimHitsAdjPst))
		{
			trimHitsAdjPst = 150;
		}
		trimmers = null;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199814u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Field position initialize: output={0}, searchapp={1}, trimhits={2}", new object[3] { outputFieldPos, searchAppIdFieldPos, trimHitsFieldPos });
		}
	}

	private void UpdateTrimHits(IRecord record, bool hasPostTrimmers)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (trimHitsFieldPos < 0 || ((IFieldTuple)record)[trimHitsFieldPos] == null)
		{
			return;
		}
		if (hasPostTrimmers)
		{
			IInt32Field val = (IInt32Field)((IFieldTuple)record)[trimHitsFieldPos];
			if (!((IField)val).IsNull())
			{
				int num = val.Int32Value * trimHitsAdjPst / 100;
				((IUpdateableInt32Field)holder[trimHitsFieldPos]).Int32Value = num;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2238496u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : TrimHits: Old value: " + val.Int32Value + " New value:" + num);
				}
			}
		}
		else
		{
			holder[trimHitsFieldPos].UpdateForOutput(((IFieldTuple)record)[trimHitsFieldPos]);
		}
	}

	private void HasTrimmers(IRecord record)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		SecurityTrimmerSetup.AddPreviousValue(record, stringBuilder, outputFieldPos);
		InvokeCsts(stringBuilder, record);
		string text = stringBuilder.ToString().Trim();
		((IUpdateableStringField)holder[outputFieldPos]).StringValue = text;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199815u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Number of Security CST Pre Trimmers: {0}", new object[1] { trimmers.Length });
			ULS.SendTraceTag(2199816u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Security CST Pre ='" + text + "'");
		}
	}

	private void NoTrimmersPresent(IRecord record)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199817u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Security CST Pre has zero trimmers");
		}
		if (((IFieldTuple)record)[outputFieldPos] != null)
		{
			holder[outputFieldPos].UpdateForOutput(((IFieldTuple)record)[outputFieldPos]);
		}
	}

	private void InvokeCsts(StringBuilder values, IRecord record)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		IDictionary<string, object> dictionary = SetupTrimForQuery();
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		if (trimmers == null)
		{
			return;
		}
		for (int i = 0; i < trimmers.Length; i++)
		{
			if (trimmers[i].TrimmerPre != null)
			{
				IEnumerable<Tuple<Claim, bool>> enumerable = trimmers[i].TrimmerPre.AddAccess(dictionary, identity);
				if (enumerable == null)
				{
					continue;
				}
				foreach (Tuple<Claim, bool> item3 in enumerable)
				{
					Claim item = item3.Item1;
					bool item2 = item3.Item2;
					if (item != null)
					{
						FastSecurityEncoder val = new FastSecurityEncoder(item.ClaimType, item.ValueType, item.OriginalIssuer, ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).Operator.DomainId);
						string text = val.EncodeClaim(item.Value, item2);
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(2199819u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Trimmer Pre Claim: " + (item2 ? "DENY" : "ALLOW") + " Type=" + item.ClaimType + " Issuer=" + item.OriginalIssuer + " claimsValue=" + item.Value + " --> " + text);
						}
						values.Append(text).Append(' ');
					}
					else
					{
						ULS.SendTraceTag(2199820u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : TrimmerPre returned null claim back. Ignoring.");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2199821u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, string.Concat(componentName, " : TrimmerPre suspicious, not invoked. Trimmer:", trimmers[i], "Pre:", (trimmers[i].TrimmerPre == null) ? "empty" : "ok"));
			}
		}
	}

	private static IDictionary<string, object> SetupTrimForQuery()
	{
		IDictionary<string, object> result = null;
		PagingCookie pagingCookie = PagingCookieCache.Instance.PagingCookie;
		if (pagingCookie != null)
		{
			result = pagingCookie.SessionProperties;
		}
		return result;
	}

	private void SetMetaAndNextRecord(IRecord r)
	{
		holder.Metadata.UpdateFrom(r.Metadata);
		((SingleOutputProducer<SecurityTrimmerPreOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	private void PopulateFields(IRecord r)
	{
		for (int i = 0; i < ((RecordProducerBase<SecurityTrimmerPreOperator>)(object)this).OutputType.RecordType.Count; i++)
		{
			if (i != trimHitsFieldPos && i != outputFieldPos && ((IFieldTuple)r)[i] != null)
			{
				holder[i].UpdateForOutput(((IFieldTuple)r)[i]);
			}
		}
	}
}
