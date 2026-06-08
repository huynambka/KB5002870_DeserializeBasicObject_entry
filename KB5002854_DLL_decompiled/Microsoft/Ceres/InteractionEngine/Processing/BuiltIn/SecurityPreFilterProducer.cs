using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class SecurityPreFilterProducer : TransformationBasedProducer<SecurityPreFilterOperator>
{
	private const char PrefixDenyChar = '9';

	private static string componentName = typeof(SecurityPreFilterProducer).FullName;

	private IUpdateableTreeNodeField queryTreeField;

	private IUpdateableStringField claimSetField;

	private int queryFieldPos;

	private int claimSetFieldPos;

	private int tenantFieldPos;

	private int propertyBagFieldPos = -1;

	private readonly LogContext log = SecurityPreFilterOperator.LogContext;

	public override void ProcessRecordCore(IRecord record)
	{
		bool tracingVerbose = false;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			tracingVerbose = true;
			string text;
			try
			{
				text = Thread.CurrentPrincipal.Identity.Name;
			}
			catch (Exception ex)
			{
				text = "(failed: " + ex.Message + ")";
			}
			ULS.SendTraceTag(2199680u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : CurrentPrincipal: <name>'{0}'</name>", new object[1] { text });
		}
		if (claimSetFieldPos >= 0)
		{
			((IUpdateableField)claimSetField).UpdateFrom(((IFieldTuple)record)[claimSetFieldPos]);
		}
		if (queryFieldPos >= 0)
		{
			((IUpdateableField)queryTreeField).UpdateFrom(((IFieldTuple)record)[queryFieldPos]);
		}
		bool searchAllTenant = GetSearchAllTenant(record, tracingVerbose);
		string tenantIdInput = GetTenantIdInput(record);
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)1654287269))
		{
			ULS.SendTraceTag(18359821u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : CompareClaimSetAsProperty flight is on. Will both sending claimset as a property and generating pre-filter query tree.", new object[1] { componentName });
			HandleFallThrough(record, searchAllTenant);
			HandleSecurityPreFiltering(record, searchAllTenant);
		}
		else if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)453138747))
		{
			ULS.SendTraceTag(18359822u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : ClaimSetAsProperty flight is on. Suppressing pre-filter generation and generating non-executable placeholder pre-filter as a safety measure", new object[1] { componentName });
			HandleFallThrough(record, searchAllTenant);
			TreeNode treeNode = queryTreeField.TreeNode;
			SecurityTrimmingHelper.AttachPlaceholderFilterToQueryTree(ref treeNode, !searchAllTenant, ((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SecurityFieldName);
			queryTreeField.TreeNode = WildcardRewrite(treeNode, null, updateFirstChild: true, tenantIdInput);
		}
		else
		{
			HandleSecurityPreFiltering(record, searchAllTenant);
		}
		base.SetNextRecord();
		ULS.SendTraceTag(6411034u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
	}

	private void HandleFallThrough(IRecord record, bool searchAllTenant)
	{
		ULS.SendTraceTag(18359823u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : Sending claimset as a property.", new object[1] { componentName });
		if (searchAllTenant)
		{
			ULS.SendTraceTag(18359824u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : SearchAllTenantContent query, clearing the claim set.", new object[1] { componentName });
			if (claimSetFieldPos >= 0)
			{
				claimSetField.StringValue = "unrestricted";
			}
		}
	}

	private void HandleSecurityPreFiltering(IRecord record, bool searchAllTenant)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (searchAllTenant)
		{
			ULS.SendTraceTag(6341397u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : SearchAllTenantContent query, suppressing pre-filter generation.", new object[1] { componentName });
		}
		else if (queryFieldPos >= 0 && claimSetFieldPos >= 0)
		{
			ULS.SendTraceTag(18359825u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, "{0} : Generating pre-filter query tree", new object[1] { componentName });
			TreeNode treeNode = ((IUpdateableTreeNodeField)((IFieldTuple)record)[queryFieldPos]).TreeNode;
			string stringValue = ((IUpdateableStringField)((IFieldTuple)record)[claimSetFieldPos]).StringValue;
			queryTreeField.TreeNode = AddSecurityFilter(treeNode, stringValue, GetTenantIdInput(record));
		}
		else
		{
			ULS.SendTraceTag(2199681u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Did not find the correct inputs for producing security filter: queryFieldPos=" + queryFieldPos + " and claimSetFieldPos=" + claimSetFieldPos);
		}
	}

	protected override void Initialize(TransformationHandler handler)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		queryFieldPos = ((RecordProducerBase<SecurityPreFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.QueryTreeFieldName);
		claimSetFieldPos = ((RecordProducerBase<SecurityPreFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SecurityFieldName);
		if (((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.PropertyBagFieldName != null)
		{
			propertyBagFieldPos = ((RecordProducerBase<SecurityPreFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.PropertyBagFieldName);
		}
		else
		{
			propertyBagFieldPos = -1;
		}
		if (!string.IsNullOrEmpty(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.TenantFieldName))
		{
			tenantFieldPos = ((RecordProducerBase<SecurityPreFilterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.TenantFieldName);
		}
		else
		{
			tenantFieldPos = -1;
		}
		queryTreeField = (IUpdateableTreeNodeField)handler.GetHolderFor(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.QueryTreeFieldName);
		claimSetField = (IUpdateableStringField)handler.GetHolderFor(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SecurityFieldName);
	}

	private static OrNode BuildOrNode(string[] acls, bool isDeny)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		OrNode val = new OrNode();
		for (int i = 0; i < acls.Length; i++)
		{
			TokenNode val2 = null;
			if (isDeny)
			{
				if (acls[i][0] != '9')
				{
					StringBuilder stringBuilder = new StringBuilder(acls[i].Length + 2);
					stringBuilder.Append('9').Append(acls[i]);
					val2 = BuildTokenNode(stringBuilder.ToString());
				}
				else
				{
					val2 = BuildTokenNode(acls[i]);
				}
			}
			else if (acls[i][0] != '9')
			{
				val2 = BuildTokenNode(acls[i]);
			}
			if (val2 != null)
			{
				((GroupNode)val).AddNode((TreeNode)(object)val2);
			}
		}
		return val;
	}

	private static TokenNode BuildTokenNode(string text)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return new TokenNode(text);
	}

	private TreeNode AddSecurityFilter(TreeNode treeNode, string claimSetInput, string tenantId)
	{
		if (!((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.Enabled)
		{
			return treeNode;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			if (treeNode != null)
			{
				ULS.SendTraceTag(2199682u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Original QueryTree for modifications for tenant: " + tenantId + ".");
			}
			else
			{
				ULS.SendTraceTag(2199683u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Will place filter in new query tree node");
			}
			if (string.IsNullOrWhiteSpace(claimSetInput))
			{
				ULS.SendTraceTag(2199684u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : No ACLs provided. Not modifying tree.");
				return treeNode;
			}
		}
		string[] array = ((claimSetInput != null) ? claimSetInput.Split(' ') : new string[0]);
		int num = 0;
		int num2 = 0;
		IList<string> list = new List<string>();
		IList<string> list2 = new List<string>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				if (array[i][0] == '9')
				{
					num2++;
					list2.Add(array[i]);
				}
				else if (FastAceUtils.IsRequired(array[i]))
				{
					list.Add(FastAceUtils.StripRequired(array[i]));
				}
				else
				{
					num++;
					list2.Add(array[i]);
				}
			}
		}
		TreeNode val = AddSecurityFilter(treeNode, list2.ToArray(), num, num2, list, tenantId);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199685u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Security QueryTree: " + val);
		}
		return val;
	}

	private static bool HasWildcardProperties(TreeNode query)
	{
		if (query == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		IEnumerator<KeyValuePair<string, object>> enumerator = query.Properties.GetEnumerator();
		bool flag3 = enumerator.MoveNext();
		while (flag3)
		{
			KeyValuePair<string, object> current = enumerator.Current;
			if (string.Compare(current.Key, "Text", StringComparison.Ordinal) == 0 && string.Compare("*", (string)current.Value, StringComparison.Ordinal) == 0)
			{
				flag2 = true;
				if (flag)
				{
					break;
				}
			}
			if (!flag && string.Compare(current.Key, "Wildcard", StringComparison.Ordinal) == 0 && (bool)current.Value)
			{
				flag = true;
				if (flag2)
				{
					break;
				}
			}
			flag3 = enumerator.MoveNext();
		}
		if (flag)
		{
			return flag2;
		}
		return false;
	}

	private TreeNode ModifyWildcardProperties(TreeNode current, TreeNode previous, bool firstChildUpdate, string tenantId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		if (current == null)
		{
			return null;
		}
		if (HasWildcardProperties(current) && current is StringNode && !string.IsNullOrEmpty(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SchemaTenantFieldName) && !string.IsNullOrEmpty(tenantId))
		{
			TokenNode val = new TokenNode(tenantId);
			val.Weight = 1f;
			TokenNode firstChild = val;
			ScopeNode val2 = new ScopeNode(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SchemaTenantFieldName);
			((TreeNode)val2).FirstChild = (TreeNode)(object)firstChild;
			((TreeNode)val2).NextSibling = current.NextSibling;
			ScopeNode val3 = val2;
			if (previous != null)
			{
				if (firstChildUpdate)
				{
					previous.FirstChild = (TreeNode)(object)val3;
				}
				else
				{
					previous.NextSibling = (TreeNode)(object)val3;
				}
			}
			current.NextSibling = null;
			current.FirstChild = null;
			current = (TreeNode)(object)val3;
		}
		return current;
	}

	private TreeNode WildcardRewrite(TreeNode treeNode, TreeNode previous, bool updateFirstChild, string tenantId)
	{
		if (treeNode != null)
		{
			if (treeNode.FirstChild != null)
			{
				WildcardRewrite(treeNode.FirstChild, treeNode, updateFirstChild: true, tenantId);
			}
			if (treeNode.NextSibling != null)
			{
				WildcardRewrite(treeNode.NextSibling, treeNode, updateFirstChild: false, tenantId);
			}
			TreeNode val = ModifyWildcardProperties(treeNode, previous, updateFirstChild, tenantId);
			if (previous == null)
			{
				treeNode = val;
			}
		}
		return treeNode;
	}

	private TreeNode AddSecurityFilter(TreeNode treeNode, string[] acls, int allowAcls, int denyAcls, IList<string> requiredAces, string tenantId)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2416905u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, string.Concat(componentName, " : Security Wildcard Before: <name>", treeNode, "</name>"));
		}
		treeNode = WildcardRewrite(treeNode, null, updateFirstChild: true, tenantId);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2416906u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, string.Concat(componentName, " : Security Wildcard After: <name>", treeNode, "</name>"));
		}
		TreeNode result = treeNode;
		if (allowAcls == 1 && denyAcls == 0)
		{
			result = AndNotWithoutOrNodes(treeNode, acls, onlyFilterNode: false, requiredAces);
		}
		else if (allowAcls == 1 && denyAcls > 0)
		{
			result = AndNotWithDenyOrNodes(treeNode, acls, onlyFilterNode: false, requiredAces);
		}
		else if (allowAcls > 1)
		{
			result = AndNotWithTwoOrNodes(treeNode, acls, onlyFilterNode: false, requiredAces);
		}
		else if (allowAcls == 0 && denyAcls == 0)
		{
			if (requiredAces != null && requiredAces.Count > 0)
			{
				ScopeNode val = BuildScopeNode();
				if (requiredAces.Count == 1)
				{
					((UnaryNode)val).Node = (TreeNode)(object)BuildTokenNode(requiredAces[0]);
				}
				else
				{
					((UnaryNode)val).Node = (TreeNode)new AndNode();
					foreach (string requiredAce in requiredAces)
					{
						((GroupNode)(AndNode)((UnaryNode)val).Node).AddNode((TreeNode)(object)BuildTokenNode(requiredAce));
					}
				}
				FilterNode val2 = new FilterNode();
				((UnaryNode)val2).Node = (TreeNode)(object)val;
				FilterNode val3 = val2;
				if (treeNode != null)
				{
					AndNode val4 = new AndNode();
					((GroupNode)val4).AddNode(treeNode);
					((GroupNode)val4).AddNode((TreeNode)(object)val3);
					result = (TreeNode)(object)val4;
				}
				else
				{
					result = (TreeNode)(object)val3;
				}
			}
			else
			{
				result = treeNode;
			}
		}
		else if (allowAcls == 0 && denyAcls == 1)
		{
			result = NotNodeWithDenyTokenNode(treeNode, acls, onlyFilterNode: false, requiredAces);
		}
		else if (allowAcls == 0 && denyAcls > 1)
		{
			result = NotNodeWithDenyOrNodes(treeNode, acls, onlyFilterNode: false, requiredAces);
		}
		return result;
	}

	private TreeNode AttachFilterNode(TreeNode treeNode, TreeNode toFilter, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		TreeNode val = toFilter;
		if (requiredAces != null && requiredAces.Count > 0)
		{
			AndNode val2 = new AndNode();
			((GroupNode)val2).AddNode(val);
			foreach (string requiredAce in requiredAces)
			{
				ScopeNode val3 = BuildScopeNode();
				((UnaryNode)val3).Node = (TreeNode)(object)BuildTokenNode(requiredAce);
				((GroupNode)val2).AddNode((TreeNode)(object)val3);
			}
			val = (TreeNode)(object)val2;
		}
		FilterNode val4 = new FilterNode();
		((UnaryNode)val4).Node = val;
		FilterNode val5 = val4;
		if (treeNode == null || onlyFilterNode)
		{
			return (TreeNode)(object)val5;
		}
		AndNode val6 = new AndNode();
		((GroupNode)val6).AddNode(treeNode);
		((GroupNode)val6).AddNode((TreeNode)(object)val5);
		return (TreeNode)(object)val6;
	}

	private TreeNode AndNotWithoutOrNodes(TreeNode treeNode, string[] acls, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNotNode val = new AndNotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildTokenNode(acls[0]);
		ScopeNode val3 = BuildScopeNode();
		StringBuilder stringBuilder = new StringBuilder(acls[0].Length + 2);
		stringBuilder.Append('9').Append(acls[0]);
		((UnaryNode)val3).Node = (TreeNode)(object)BuildTokenNode(stringBuilder.ToString());
		((OrderedGroupNode)val).PrimaryNode = (TreeNode)(object)val2;
		((OrderedGroupNode)val).AddSecondaryNode((TreeNode)(object)val3);
		return AttachFilterNode(treeNode, (TreeNode)(object)val, onlyFilterNode, requiredAces);
	}

	private TreeNode AndNotWithDenyOrNodes(TreeNode treeNode, string[] acls, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNotNode val = new AndNotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildTokenNode(acls[0]);
		ScopeNode val3 = BuildScopeNode();
		((UnaryNode)val3).Node = (TreeNode)(object)BuildOrNode(acls, isDeny: true);
		((OrderedGroupNode)val).PrimaryNode = (TreeNode)(object)val2;
		((OrderedGroupNode)val).AddSecondaryNode((TreeNode)(object)val3);
		return AttachFilterNode(treeNode, (TreeNode)(object)val, onlyFilterNode, requiredAces);
	}

	private TreeNode AndNotWithTwoOrNodes(TreeNode treeNode, string[] acls, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AndNotNode val = new AndNotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildOrNode(acls, isDeny: false);
		ScopeNode val3 = BuildScopeNode();
		((UnaryNode)val3).Node = (TreeNode)(object)BuildOrNode(acls, isDeny: true);
		((OrderedGroupNode)val).PrimaryNode = (TreeNode)(object)val2;
		((OrderedGroupNode)val).AddSecondaryNode((TreeNode)(object)val3);
		return AttachFilterNode(treeNode, (TreeNode)(object)val, onlyFilterNode, requiredAces);
	}

	private TreeNode NotNodeWithDenyTokenNode(TreeNode treeNode, string[] acls, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildTokenNode(acls[0]);
		((UnaryNode)val).Node = (TreeNode)(object)val2;
		return AttachFilterNode(treeNode, (TreeNode)(object)val, onlyFilterNode, requiredAces);
	}

	private TreeNode NotNodeWithDenyOrNodes(TreeNode treeNode, string[] acls, bool onlyFilterNode, IList<string> requiredAces)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		NotNode val = new NotNode();
		ScopeNode val2 = BuildScopeNode();
		((UnaryNode)val2).Node = (TreeNode)(object)BuildOrNode(acls, isDeny: true);
		((UnaryNode)val).Node = (TreeNode)(object)val2;
		return AttachFilterNode(treeNode, (TreeNode)(object)val, onlyFilterNode, requiredAces);
	}

	private ScopeNode BuildScopeNode()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return new ScopeNode(((RecordProducerBase<SecurityPreFilterOperator>)(object)this).Operator.SecurityFieldName);
	}

	private string GetTenantIdInput(IRecord record)
	{
		string result = string.Empty;
		if (tenantFieldPos >= 0)
		{
			IField obj = ((IFieldTuple)record)[tenantFieldPos];
			IGuidField val = (IGuidField)(object)((obj is IGuidField) ? obj : null);
			if (val != null && !((IField)val).IsNull())
			{
				result = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { val.GuidValue });
			}
			else
			{
				IField obj2 = ((IFieldTuple)record)[tenantFieldPos];
				IInt32Field val2 = (IInt32Field)(object)((obj2 is IInt32Field) ? obj2 : null);
				if (val2 != null && !((IField)val2).IsNull())
				{
					result = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { val2.Int32Value });
				}
				else
				{
					ULS.SendTraceTag(2199686u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : TenantId field support only for GUID and Int32 types. Ignoring tenant ID!");
				}
			}
		}
		return result;
	}

	private bool GetSearchAllTenant(IRecord record, bool tracingVerbose)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		bool flag = false;
		if (propertyBagFieldPos >= 0)
		{
			IBucketField val = (IBucketField)((IFieldTuple)record)[propertyBagFieldPos];
			if (val != null && !((IField)val).IsNull())
			{
				IField val2 = val["SearchAllTenantContent"];
				if (val2 != null)
				{
					IBooleanField val3 = (IBooleanField)(object)((val2 is IBooleanField) ? val2 : null);
					if (val3 != null)
					{
						flag = val3.BooleanValue;
						if (tracingVerbose)
						{
							ULS.SendTraceTag(6341394u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "{0} : SearchAllTenantContent={1}", new object[2] { componentName, flag });
						}
					}
					else if (tracingVerbose)
					{
						ULS.SendTraceTag(6341395u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "{0} : SearchAllTenantContent query property is not boolean (type={1}, value={2})", new object[3]
						{
							componentName,
							((object)val2).GetType().Name,
							val2.Value ?? "(null)"
						});
					}
				}
				else if (tracingVerbose)
				{
					ULS.SendTraceTag(6341396u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "{0} : SearchAllTenantContent query property is not set", new object[1] { componentName });
				}
			}
		}
		return flag;
	}
}
