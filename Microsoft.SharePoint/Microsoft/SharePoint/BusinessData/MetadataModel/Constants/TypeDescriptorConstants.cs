using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x02003676 RID: 13942
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class TypeDescriptorConstants
	{
		// Token: 0x0401A7F5 RID: 108533
		public const string ComplexFormattingPropertyName = "ComplexFormatting";

		// Token: 0x0401A7F6 RID: 108534
		public const string FormatStringPropertyName = "FormatString";

		// Token: 0x0401A7F7 RID: 108535
		public const string RendererDefinitionPropertyName = "RendererDefinition";

		// Token: 0x0401A7F8 RID: 108536
		public const string SuppressCrawlPropertyName = "SuppressCrawl";

		// Token: 0x0401A7F9 RID: 108537
		public const string SizePropertyName = "Size";

		// Token: 0x0401A7FA RID: 108538
		public const string DecimalDigitsPropertyName = "Decimal Digits";

		// Token: 0x0401A7FB RID: 108539
		internal const string SpGetTypeDescriptorById = "proc_ar_GetTypeDescriptorById";

		// Token: 0x0401A7FC RID: 108540
		internal const string SpCreateTypeDescriptor = "proc_ar_CreateTypeDescriptor";

		// Token: 0x0401A7FD RID: 108541
		internal const string SpUpdateTypeDescriptorById = "proc_ar_UpdateTypeDescriptorById";

		// Token: 0x0401A7FE RID: 108542
		internal const string SpDeleteTypeDescriptorById = "proc_ar_DeleteTypeDescriptorById";

		// Token: 0x0401A7FF RID: 108543
		internal const string SpGetChildTypeDescriptorsByTypeDescriptorId = "proc_ar_GetChildTypeDescriptorsForTypeDescriptorWithCount";

		// Token: 0x0401A800 RID: 108544
		internal const string SpGetRootTypeDescriptorByParameterId = "proc_ar_GetRootTypeDescriptorForParameter";

		// Token: 0x0401A801 RID: 108545
		internal const string SpGetTypeDescriptorForDottedPath = "proc_ar_GetTypeDescriptorForDottedPath";

		// Token: 0x0401A802 RID: 108546
		internal const string SpGetTypeDescriptorsByNameAndParameter = "proc_ar_GetTypeDescriptorsByNameAndParameter";

		// Token: 0x0401A803 RID: 108547
		internal const string SpGetTypeDescriptorsForFilterDescriptorWithCount = "proc_ar_GetTypeDescriptorsForFilterDescriptorWithCount";

		// Token: 0x0401A804 RID: 108548
		internal const string SpSetDefaultValuesForTypeDescriptor = "proc_ar_SetDefaultValuesForTypeDescriptor";

		// Token: 0x0401A805 RID: 108549
		internal const string SpGetDefaultValuesForTypeDescriptor = "proc_ar_GetDefaultValuesForTypeDescriptor";

		// Token: 0x0401A806 RID: 108550
		internal const string SpDeleteDefaultValue = "proc_ar_DeleteDefaultValue";

		// Token: 0x0401A807 RID: 108551
		internal const string SpGetDefaultViewForMethodInstanceType = "proc_ar_GetViewByMethodInstanceType";

		// Token: 0x0401A808 RID: 108552
		internal const string SpGetViewByMethodInstanceName = "proc_ar_GetViewByMethodInstance";

		// Token: 0x0401A809 RID: 108553
		internal const string ColNameParameterId = "ParameterId";

		// Token: 0x0401A80A RID: 108554
		internal const string ColNameParentTypeDescriptorId = "ParentTypeDescriptorId";

		// Token: 0x0401A80B RID: 108555
		internal const string ColNameTypeName = "TypeName";

		// Token: 0x0401A80C RID: 108556
		internal const string ColNameLobName = "LobName";

		// Token: 0x0401A80D RID: 108557
		internal const string ColNameRules = "Rules";

		// Token: 0x0401A80E RID: 108558
		internal const string ColNameContainsRules = "ChildrenContainRules";

		// Token: 0x0401A80F RID: 108559
		internal const string ColNameContainsIdentifier = "ContainsIdentifier";

		// Token: 0x0401A810 RID: 108560
		internal const string ColNameIdentifierId = "IdentifierId";

		// Token: 0x0401A811 RID: 108561
		internal const string ColNameContainsFilterDescriptor = "ContainsFilterDescriptor";

		// Token: 0x0401A812 RID: 108562
		internal const string ColNameFilterDescriptorId = "FilterDescriptorId";

		// Token: 0x0401A813 RID: 108563
		internal const string ColNameAssociationId = "AssociationId";

		// Token: 0x0401A814 RID: 108564
		internal const string ColNameContainsReadOnly = "ContainsReadOnly";

		// Token: 0x0401A815 RID: 108565
		internal const string ColNameFlags = "Flags";

		// Token: 0x0401A816 RID: 108566
		internal const string ColNameMethodInstanceId = "MethodInstanceId";

		// Token: 0x0401A817 RID: 108567
		internal const string ColNameMethodInstanceName = "MethodInstanceName";

		// Token: 0x0401A818 RID: 108568
		internal const string ColNameValue = "Value";

		// Token: 0x0401A819 RID: 108569
		internal const string ColName_IdentifierName = "_IdentifierName";

		// Token: 0x0401A81A RID: 108570
		internal const string ColName_IdentifierEntityName = "_IdentifierEntityName";

		// Token: 0x0401A81B RID: 108571
		internal const string ColName_IdentifierEntityNamespace = "_IdentifierEntityNamespace";

		// Token: 0x0401A81C RID: 108572
		internal const string ColName_AssociationName = "_AssociationName";

		// Token: 0x0401A81D RID: 108573
		internal const string ColName_AssociationEntityName = "_AssociationEntityName";

		// Token: 0x0401A81E RID: 108574
		internal const string ColName_AssociationEntityNamespace = "_AssociationEntityNamespace";

		// Token: 0x0401A81F RID: 108575
		internal const string ParamNameParameterId = "@ParameterId";

		// Token: 0x0401A820 RID: 108576
		internal const string ParamNameParentTypeDescriptorId = "@ParentTypeDescriptorId";

		// Token: 0x0401A821 RID: 108577
		internal const string ParamNameParentTypeDescriptorOrParameterId = "@ParentTypeDescriptorOrParameterId";

		// Token: 0x0401A822 RID: 108578
		internal const string ParamNameDottedPath = "@DottedPath";

		// Token: 0x0401A823 RID: 108579
		internal const string ParamNameTypeName = "@TypeName";

		// Token: 0x0401A824 RID: 108580
		internal const string ParamNameLobName = "@LobName";

		// Token: 0x0401A825 RID: 108581
		internal const string ParamNameRules = "@Rules";

		// Token: 0x0401A826 RID: 108582
		internal const string ParamNameChildrenContainRules = "@ChildrenContainRules";

		// Token: 0x0401A827 RID: 108583
		internal const string ParamNameEntityId = "@EntityId";

		// Token: 0x0401A828 RID: 108584
		internal const string ParamNameMethodInstanceType = "@Type";

		// Token: 0x0401A829 RID: 108585
		internal const string ParamNameMethodInstanceName = "@MethodInstanceName";

		// Token: 0x0401A82A RID: 108586
		internal const string ParamNameContainsIdentifier = "@ContainsIdentifier";

		// Token: 0x0401A82B RID: 108587
		internal const string ParamNameIdentifierId = "@IdentifierId";

		// Token: 0x0401A82C RID: 108588
		internal const string ParamNameContainsFilterDescriptor = "@ContainsFilterDescriptor";

		// Token: 0x0401A82D RID: 108589
		internal const string ParamNameFilterDescriptorId = "@FilterDescriptorId";

		// Token: 0x0401A82E RID: 108590
		internal const string ParamNameAssociationId = "@AssociationId";

		// Token: 0x0401A82F RID: 108591
		internal const string ParamNameContainsReadOnly = "@ContainsReadOnly";

		// Token: 0x0401A830 RID: 108592
		internal const string ParamNameFlags = "@Flags";

		// Token: 0x0401A831 RID: 108593
		internal const string ParamNameMethodInstanceId = "@MethodInstanceId";

		// Token: 0x0401A832 RID: 108594
		internal const string ParamNameTypeDescriptorId = "@TypeDescriptorId";

		// Token: 0x0401A833 RID: 108595
		internal const string ParamNameValue = "@Value";

		// Token: 0x0401A834 RID: 108596
		internal const string ParamName_IdentifierName = "@_IdentifierName";

		// Token: 0x0401A835 RID: 108597
		internal const string ParamName_IdentifierEntityName = "@_IdentifierEntityName";

		// Token: 0x0401A836 RID: 108598
		internal const string ParamName_IdentifierEntityNamespace = "@_IdentifierEntityNamespace";

		// Token: 0x0401A837 RID: 108599
		internal const string ParamName_AssociationName = "@_AssociationName";

		// Token: 0x0401A838 RID: 108600
		internal const string ParamName_AssociationEntityName = "@_AssociationEntityName";

		// Token: 0x0401A839 RID: 108601
		internal const string ParamName_AssociationEntityNamespace = "@_AssociationEntityNamespace";

		// Token: 0x0401A83A RID: 108602
		internal const int CannotFindMethodInstance = -200;

		// Token: 0x0401A83B RID: 108603
		internal const int NoViewDefinedForStereotype = -201;

		// Token: 0x0401A83C RID: 108604
		internal const int NoDefaultViewDefinedForStereotype = -202;

		// Token: 0x0401A83D RID: 108605
		internal const int TypeDescriptorNestDepthExceeded = -300;

		// Token: 0x0401A83E RID: 108606
		internal const int MultipleRoots = -302;

		// Token: 0x0401A83F RID: 108607
		internal const int MismatchedFilterDescriptor = -303;

		// Token: 0x0401A840 RID: 108608
		internal const int MismatchedParentTypeDescriptor = -304;

		// Token: 0x0401A841 RID: 108609
		internal const int ParentChildBothIsCollection = -305;

		// Token: 0x0401A842 RID: 108610
		internal const int IsCollectionTDHasMoreThanOneChild = -306;

		// Token: 0x0401A843 RID: 108611
		internal const int IdentifierReferenceCouldNotBeBoundToActiveEntity = -307;

		// Token: 0x0401A844 RID: 108612
		internal const int AssociationReferenceCouldNotBeBoundToActiveEntity = -308;

		// Token: 0x0401A845 RID: 108613
		internal const int ReadonlyTypeDescriptorOnInParameter = -309;

		// Token: 0x0401A846 RID: 108614
		internal const int InvalidDefaultValue = -600;

		// Token: 0x0401A847 RID: 108615
		internal const string PrivateSerializationTagPrefixForDynamicTypes = "__pvtSerialD";

		// Token: 0x0401A848 RID: 108616
		internal const string PrivateSerializationTagPrefixForStaticTypes = "__pvtSerialS";

		// Token: 0x0401A849 RID: 108617
		internal const uint MaxTypeDescriptorNestingLevel = 20U;

		// Token: 0x0401A84A RID: 108618
		internal const int MaxTypeDescriptorCount = 500000;

		// Token: 0x0401A84B RID: 108619
		internal const int MaxDefaultValueCount = 15;

		// Token: 0x0401A84C RID: 108620
		internal const int MaxTypeDescriptorsPerTypeDescriptor = 300;

		// Token: 0x0401A84D RID: 108621
		internal const int MaxTypeDescriptorsPerFilterDescriptor = 20;
	}
}
