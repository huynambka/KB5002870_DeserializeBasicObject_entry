using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

public abstract class AbstractPolicyPreFilterProducer<T> : SingleOutputProducer<T> where T : AbstractPolicyPreFilterOperator<T>
{
	protected static readonly string ComponentName = typeof(T).FullName;

	protected static readonly Guid RecognizeSpoServiceAccountAsNonGuestKillSwitch = Guid.Parse("F0CD3C86-877A-4431-B886-4244013F3688");

	private readonly LogContext log;

	private IUpdateableRecord holder;

	private int claimSetPosition;

	private int tenantIdPosition;

	private int queryTreePosition;

	private int propertyBagPosition;

	private FastSecurityEncoder encoder;

	protected LogContext Log => log;

	protected AbstractPolicyPreFilterProducer(LogContext operatorLogContext)
	{
		log = operatorLogContext;
	}

	protected override void Initialize()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<T>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<T>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<T>)(object)this).OutputType, (IRecord)(object)holder, val);
		IRecordTypeDescriptor recordType = ((RecordProducerBase<T>)(object)this).InputProperties.RecordSetType.RecordType;
		T val2 = ((RecordProducerBase<T>)(object)this).Operator;
		claimSetPosition = recordType.Position(val2.ClaimSetFieldName);
		IRecordTypeDescriptor recordType2 = ((RecordProducerBase<T>)(object)this).InputProperties.RecordSetType.RecordType;
		T val3 = ((RecordProducerBase<T>)(object)this).Operator;
		tenantIdPosition = recordType2.Position(val3.TenantIdFieldName);
		IRecordTypeDescriptor recordType3 = ((RecordProducerBase<T>)(object)this).InputProperties.RecordSetType.RecordType;
		T val4 = ((RecordProducerBase<T>)(object)this).Operator;
		queryTreePosition = recordType3.Position(val4.QueryTreeFieldName);
		T val5 = ((RecordProducerBase<T>)(object)this).Operator;
		if (string.IsNullOrEmpty(val5.PropertyBagFieldName))
		{
			propertyBagPosition = -1;
		}
		else
		{
			IRecordTypeDescriptor recordType4 = ((RecordProducerBase<T>)(object)this).InputProperties.RecordSetType.RecordType;
			T val6 = ((RecordProducerBase<T>)(object)this).Operator;
			propertyBagPosition = recordType4.Position(val6.PropertyBagFieldName);
		}
		int position = tenantIdPosition;
		T val7 = ((RecordProducerBase<T>)(object)this).Operator;
		ThrowOnInvalidFieldPosition(position, val7.TenantIdFieldName);
		int position2 = queryTreePosition;
		T val8 = ((RecordProducerBase<T>)(object)this).Operator;
		ThrowOnInvalidFieldPosition(position2, val8.QueryTreeFieldName);
		encoder = new FastSecurityEncoder("http://searchinternal/domain", "http://www.w3.org/2001/XMLSchema#string", "searchinternal", string.Empty);
	}

	private void ThrowOnInvalidFieldPosition(int position, string fieldName)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (position >= 0)
		{
			return;
		}
		throw new EvaluationException(ComponentName + " : The position for field " + fieldName + " is unknown");
	}

	protected TreeNode AttachPolicyFilter(TreeNode inputQueryTree, TreeNode policyFilter)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		if (inputQueryTree == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(21501279u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, log.Format("{0}: Query tree is null. Falling through.", new object[1] { ComponentName }));
			}
			return null;
		}
		AndNode val = (AndNode)(object)((inputQueryTree is AndNode) ? inputQueryTree : null);
		if (val != null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(21501280u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, log.Format("{0}: Found top level and. Attaching.", new object[1] { ComponentName }));
			}
			((GroupNode)val).AddNode(policyFilter);
			return (TreeNode)(object)val;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(21501281u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, log.Format("{0}: Creating a top level and attaching to it.", new object[1] { ComponentName }));
		}
		val = new AndNode();
		((GroupNode)val).AddNode(inputQueryTree);
		((GroupNode)val).AddNode(policyFilter);
		return (TreeNode)(object)val;
	}

	protected static TokenNode BuildTokenNode(string text)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return new TokenNode(text);
	}

	protected ScopeNode BuildScopeNode()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		T val = ((RecordProducerBase<T>)(object)this).Operator;
		return new ScopeNode(val.PolicyFieldName);
	}

	private void SetMetaAndNextRecord(IRecord r, int skipFieldPos)
	{
		for (int i = 0; i < ((IFieldTuple)r).Count; i++)
		{
			if (i != skipFieldPos && ((IFieldTuple)r)[i] != null)
			{
				holder[i].UpdateForOutput(((IFieldTuple)r)[i]);
			}
		}
		holder.Metadata.UpdateFrom(r.Metadata);
		base.SetNextRecord((IRecord)(object)holder);
	}

	protected IClaimsIdentity GetClaimSet(IRecord r)
	{
		if (claimSetPosition >= 0 && ((IFieldTuple)r)[claimSetPosition] != null)
		{
			IField obj = ((IFieldTuple)r)[claimSetPosition];
			IClaimsIdentityField val = (IClaimsIdentityField)(object)((obj is IClaimsIdentityField) ? obj : null);
			if (val != null && !((IField)val).IsNull())
			{
				return val.ClaimsIdentityValue;
			}
		}
		return null;
	}

	protected Guid GetTenantId(IRecord r)
	{
		if (tenantIdPosition >= 0 && ((IFieldTuple)r)[tenantIdPosition] != null)
		{
			IField obj = ((IFieldTuple)r)[tenantIdPosition];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null && !((IField)val).IsNull() && val.GuidValue.HasValue)
			{
				return val.GuidValue.Value;
			}
		}
		return Guid.Empty;
	}

	public static bool GetExternalUser(IClaimsIdentity claimsIdentity, Guid tenantId)
	{
		string allUsersExceptExternalClaimValue = $"spo-grid-all-users/{tenantId}";
		if (claimsIdentity != null && ((IEnumerable<Claim>)claimsIdentity.Claims).Any((Claim claim) => claim.Value.Equals(allUsersExceptExternalClaimValue, StringComparison.OrdinalIgnoreCase) && claim.ClaimType.Equals("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		if (!ImsQueryInternal.IsSpo())
		{
			return false;
		}
		if (!SPKillSwitch.IsActivated(RecognizeSpoServiceAccountAsNonGuestKillSwitch, "2017-04-25", "RecognizeSpoServiceAccountAsNonGuestKillSwitch") && ImsQueryInternal.IsSpoServiceAccount(claimsIdentity))
		{
			return false;
		}
		return true;
	}

	protected TreeNode GetQueryTree(IRecord r)
	{
		if (queryTreePosition >= 0 && ((IFieldTuple)r)[queryTreePosition] != null)
		{
			IField obj = ((IFieldTuple)r)[queryTreePosition];
			ITreeNodeField val = (ITreeNodeField)(object)((obj is ITreeNodeField) ? obj : null);
			if (val != null && !((IField)val).IsNull())
			{
				return val.TreeNode;
			}
		}
		return null;
	}

	protected void UpdateQueryTree(IRecord r, TreeNode newQueryTree)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((IUpdateableTreeNodeField)holder[queryTreePosition]).TreeNode = newQueryTree;
		SetMetaAndNextRecord(r, queryTreePosition);
	}

	protected void NoUpdate(IRecord r)
	{
		SetMetaAndNextRecord(r, -1);
	}

	protected bool GetSearchAllTenant(IRecord record, bool tracingVerbose)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		bool? flag = null;
		if (propertyBagPosition >= 0)
		{
			IBucketField val = (IBucketField)((IFieldTuple)record)[propertyBagPosition];
			if (val != null && !((IField)val).IsNull())
			{
				IField val2 = val["SearchAllTenantContent"];
				if (val2 != null)
				{
					IBooleanField val3 = (IBooleanField)(object)((val2 is IBooleanField) ? val2 : null);
					if (val3 != null)
					{
						flag = val3.NullableBooleanValue;
						if (tracingVerbose)
						{
							ULS.SendTraceTag(21501282u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0} : SearchAllTenantContent={1}", ComponentName, flag);
						}
					}
					else if (tracingVerbose)
					{
						ULS.SendTraceTag(21501283u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0} : SearchAllTenantContent query property is not boolean (type={1}, value={2})", ComponentName, ((object)val2).GetType().Name, val2.Value ?? "(null)");
					}
				}
				else if (tracingVerbose)
				{
					ULS.SendTraceTag(21501312u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "{0} : SearchAllTenantContent query property is not set", ComponentName);
				}
			}
		}
		return flag == true;
	}

	protected string EncodeClaim(string claim, bool isDeny)
	{
		return encoder.EncodeClaim(claim, isDeny);
	}
}
