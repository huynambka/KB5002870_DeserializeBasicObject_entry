using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class AlternateAccessMapperProducer : ScopeIteratorProducerBase<AlternateAccessMapperOperator>
{
	private static string componentName = typeof(AlternateAccessMapperProducer).FullName;

	private ZoneBasedUriLookup uriLookup;

	private int bucketFieldPosition;

	private HashSet<string> unEscapeScopeList;

	public AlternateAccessMapperProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void InitializeInSubProducers()
	{
		bucketFieldPosition = ((IRecord)holder).Descriptor.Type.Position(((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.BucketFieldName);
		unEscapeScopeList = new HashSet<string>(((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.UnEscapeScopeList, StringComparer.OrdinalIgnoreCase);
	}

	protected override void ProcessRecordInStandaloneMode()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone urlZone = GetUrlZone((IRecord)(object)holder);
		if ((int)urlZone == 0)
		{
			return;
		}
		IBucketField val = (IBucketField)holder[bucketFieldPosition];
		IDictionaryField<string, string> val2 = val["defaultUrl"] as IDictionaryField<string, string>;
		IDictionaryField<string, string> val3 = val["zoneUrl"] as IDictionaryField<string, string>;
		if (val2 == null || val3 == null)
		{
			return;
		}
		uriLookup = new ZoneBasedUriLookup(val2.Dictionary, val3.Dictionary);
		if (((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.QueryTreeFieldName != null)
		{
			IUpdateableField obj = holder[queryTreeFieldPosition];
			IUpdateableTreeNodeField val4 = (IUpdateableTreeNodeField)(object)((obj is IUpdateableTreeNodeField) ? obj : null);
			if (val4 != null && val4.TreeNode != null)
			{
				val4.TreeNode = UpdateUriInTreeNode(val4.TreeNode, isUnEscapeScope: true);
			}
		}
		else
		{
			if (((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.MappingFieldName == null)
			{
				return;
			}
			IUpdateableField obj2 = holder[((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.MappingFieldName];
			IUpdateableStringField val5 = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
			IUpdateableField obj3 = holder[((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.MappingFieldName];
			IUpdateableTextualField val6 = (IUpdateableTextualField)(object)((obj3 is IUpdateableTextualField) ? obj3 : null);
			if (val5 != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200268u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"StringField detected.");
				}
				val5.StringValue = uriLookup.LookupAlternateUri(val5.StringValue, GetUrlZone((IRecord)(object)holder));
			}
			else if (val6 != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200269u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"TextualField detected.");
				}
				val6.ResetFieldAndAnnotations(uriLookup.LookupAlternateUri(((object)val6).ToString(), GetUrlZone((IRecord)(object)holder)));
			}
		}
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SPUrlZone urlZone = GetUrlZone((IRecord)(object)holder);
		if ((int)urlZone != 0)
		{
			IBucketField val = (IBucketField)holder[bucketFieldPosition];
			IDictionaryField<string, string> val2 = val["defaultUrl"] as IDictionaryField<string, string>;
			IDictionaryField<string, string> val3 = val["zoneUrl"] as IDictionaryField<string, string>;
			if (val2 == null || val3 == null)
			{
				return scopeSubQueryTree;
			}
			uriLookup = new ZoneBasedUriLookup(val2.Dictionary, val3.Dictionary);
			ScopeNode val4 = (ScopeNode)(object)((scopeSubQueryTree is ScopeNode) ? scopeSubQueryTree : null);
			if (val4 != null)
			{
				bool isUnEscapeScope = unEscapeScopeList.Contains(val4.Scope);
				((UnaryNode)val4).Node = UpdateUriInTreeNode(((UnaryNode)val4).Node, isUnEscapeScope);
				return (TreeNode)(object)val4;
			}
			return UpdateUriInTreeNode(scopeSubQueryTree, isUnEscapeScope: true);
		}
		return scopeSubQueryTree;
	}

	private TreeNode UpdateUriInTreeNode(TreeNode treeNode, bool isUnEscapeScope)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		SPUrlZone zone = (SPUrlZone)0;
		StringNode val = (StringNode)(object)((treeNode is StringNode) ? treeNode : null);
		TokenNode val2 = (TokenNode)(object)((treeNode is TokenNode) ? treeNode : null);
		WildcardNode val3 = (WildcardNode)(object)((treeNode is WildcardNode) ? treeNode : null);
		BoundaryNode val4 = (BoundaryNode)(object)((treeNode is BoundaryNode) ? treeNode : null);
		if (val4 != null)
		{
			TreeNode firstChild = treeNode.FirstChild;
			TokenNode val5 = (TokenNode)(object)((firstChild is TokenNode) ? firstChild : null);
			if (val5 != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200270u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"TokenNode detected.");
				}
				val5.Token = uriLookup.LookupAlternateUri(val5.Token, zone, escape: false, isUnEscapeScope).Trim();
			}
			return treeNode;
		}
		if (val != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200271u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"StringNode detected.");
			}
			val.Text = uriLookup.LookupAlternateUri(val.Text, zone, escape: false, isUnEscapeScope);
			TreeNode firstChild2 = ((TreeNode)val).FirstChild;
			TokenNode val6 = (TokenNode)(object)((firstChild2 is TokenNode) ? firstChild2 : null);
			if (val6 != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2200272u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"TokenNode detected.");
				}
				val6.Token = uriLookup.LookupAlternateUri(val6.Token, zone, escape: false, isUnEscapeScope);
			}
			return (TreeNode)(object)val;
		}
		if (val2 != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(3991169u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"TokenNode detected.");
			}
			val2.Token = uriLookup.LookupAlternateUri(val2.Token, zone, escape: false, isUnEscapeScope);
			return (TreeNode)(object)val2;
		}
		if (val3 != null)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2200273u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + $"WildcardNode detected.");
			}
			val3.Token = uriLookup.LookupAlternateUri(val3.Token, zone, escape: false, isUnEscapeScope);
			return (TreeNode)(object)val3;
		}
		return treeNode;
	}

	private SPUrlZone GetUrlZone(IRecord record)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		int int32Value = ((IInt32Field)record[((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator.UrlZoneFieldName]).Int32Value;
		if (!Enum.IsDefined(typeof(SPUrlZone), int32Value))
		{
			EvaluationException ex = new EvaluationException("Invalid SharePoint URL zone: " + int32Value);
			ex.OriginatingOperator = ((RecordProducerBase<AlternateAccessMapperOperator>)(object)this).Operator;
			throw ex;
		}
		return (SPUrlZone)int32Value;
	}
}
