using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Security;
using System.Threading;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class DLPQuerySecurityProducer : ScopeIteratorProducerBase<DLPQuerySecurityOperator>
{
	private static HashSet<string> AuthorizedWebTemplateIdentifiers = new HashSet<string> { "EDISC", "POLICYCTR" };

	private bool isDLPAuthorized;

	private int propertyBagPosition = -1;

	private int selectPropertiesPosition = -1;

	private Guid tenantId = Guid.Empty;

	private int tenantIdPosition = -1;

	private HashSet<string> classificationScopes;

	public DLPQuerySecurityProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		base.Initialize();
		tenantIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).Operator.TenantIdFieldName, true);
		selectPropertiesPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).Operator.SelectPropertiesFieldName, true);
		propertyBagPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).Operator.PropertyBagFieldName, true);
		classificationScopes = new HashSet<string>(((RecordProducerBase<DLPQuerySecurityOperator>)(object)this).Operator.Scopes);
	}

	protected override void ProcessRecordInScopeIterationMode()
	{
		ULS.SendTraceTag(18359882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPSecurityTrimmerProducer.ProcessRecordInScopeIterationMode :: record={0}", new object[1] { holder });
		tenantId = DLPUtilities.GetTenantIdFromRecord((IRecord)(object)holder, tenantIdPosition, true);
		try
		{
			IListField<string> val = holder[selectPropertiesPosition] as IListField<string>;
			isDLPAuthorized = CanAccessDataLossPreventionProperties((IRecord)(object)holder);
			if (isDLPAuthorized)
			{
				return;
			}
			if (val != null)
			{
				for (int i = 0; i < ((IListField)val).Count; i++)
				{
					string text = val[i];
					if (classificationScopes.Contains(text, StringComparer.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(18359884u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPSecurityTrimmerProducer.ProcessRecordInScopeIterationMode :: tenantId={0}; selectProperty={1}; User is not authorized for data-loss-prevention properties, but attempted to access at least one as a select property.", new object[2] { tenantId, text });
						throw new SecurityAccessDeniedException("You do not have access to this property: " + text);
					}
				}
			}
			base.ProcessRecordInScopeIterationMode();
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SecurityAccessDeniedException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(18359885u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPSecurityTrimmerProducer.ProcessRecordInScopeIterationMode :: tenantId={0}; exception={1}", new object[2] { tenantId, ex4 });
			throw;
		}
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		if (!isDLPAuthorized)
		{
			ScopeNode val = (ScopeNode)(object)((scopeSubQueryTree is ScopeNode) ? scopeSubQueryTree : null);
			if (val == null || val.Scope == null)
			{
				ULS.SendTraceTag(18359886u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySecurityProducer.ProcessScopeSubQueryTree ::tenantId={0};  Argument is null or is not a ScopeNode.", new object[1] { tenantId });
				return scopeSubQueryTree;
			}
			string scope = val.Scope;
			if (classificationScopes.Contains(scope, StringComparer.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(18359887u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPQuerySecurityProducer.ProcessScopeSubQueryTree :: tenantId={0}; property={1}; Attempt by unauthorized user to access data-loss-prevention properties.", new object[2] { tenantId, scope });
				throw new SecurityAccessDeniedException("You do not have access to the property identified in this scope: " + scopeSubQueryTree);
			}
			ULS.SendTraceTag(18359888u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPQuerySecurityProducer.ProcessScopeSubQueryTree :: tenantId={0}; scopeSubQueryTree={1}; Erroneously entered ProcessScopeSubQueryTree with an argument that is not a classification property.  This should not have happened because the scopes of the associated operator should only contain classification properties.", new object[2]
			{
				tenantId,
				((object)scopeSubQueryTree).ToString()
			});
			return scopeSubQueryTree;
		}
		return scopeSubQueryTree;
	}

	private bool CanAccessDataLossPreventionProperties(IRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		IField obj = ((IFieldTuple)record)[propertyBagPosition];
		IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
		if (val == null)
		{
			ULS.SendTraceTag(18359889u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySecurityProducer.CanAccessDataLossPreventionProperties :: tenantId={0}; The record did not have a 'PropertyBag' entry.   We cannot determine if the user has permission, so we assume not.", new object[1] { tenantId });
			return false;
		}
		IField obj2 = ((IBucketField)val)["RootWebTemplate"];
		IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
		if (val2 == null)
		{
			ULS.SendTraceTag(18359890u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySecurityProducer.CanAccessDataLossPreventionProperties :: tenantId={0}; The record did not have a 'RootWebTemplate' entry in its 'PropertyBag' or the value was not of type IStringField.   We cannot determine if the user has permission, so we assume not.", new object[1] { tenantId });
			return false;
		}
		if (AuthorizedWebTemplateIdentifiers.Contains(val2.StringValue, StringComparer.Ordinal))
		{
			ULS.SendTraceTag(18359891u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySecurityProducer.CanAccessDataLossPreventionProperties :: tenantId={0}; RootWebTemplate={1}; The query comes from an authorized template.  The user, by virtue of having access to an authorized template, has permission to query for data-loss-prevention properties.", new object[2] { tenantId, val2.StringValue });
			return true;
		}
		ULS.SendTraceTag(18359892u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "DLPQuerySecurityProducer.CanAccessDataLossPreventionProperties :: tenantId={0}; RootWebTemplate={1}; The query does not come from an authorized template.  If the query contains data-loss-prevention properties, it will be rejected.  Identifier for the web template where the query originated: ", new object[2] { tenantId, val2.StringValue });
		return false;
	}
}
