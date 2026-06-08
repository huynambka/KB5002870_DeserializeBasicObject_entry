using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Search.Platform.Parallax.Core.Model;
using Microsoft.Search.Platform.Parallax.Core.Schema;
using Microsoft.Search.Platform.Parallax.Core.Schema.Value;
using Microsoft.Search.Platform.Parallax.Customization;

namespace Microsoft.SharePoint.Flighting;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
public sealed class _ParallaxSchemaProvider_SchemaProvider_ : SchemaProvider
{
	private static readonly Schema schema;

	public override Schema Schema => schema;

	static _ParallaxSchemaProvider_SchemaProvider_()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Expected O, but got Unknown
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Expected O, but got Unknown
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Expected O, but got Unknown
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Expected O, but got Unknown
		schema = SchemaProvider.CreateSchema(Guid.Parse("5dbeb9d8d9ed4bc89186724d2ce4f435"), "ParallaxSchemaProvider", "ParallaxSchemaProvider");
		TypeSchema val = SchemaProvider.CreateTypeSchema<IExpFeature>(string.Empty, schema, (TypeMultiplicityKind)0, (Type)null);
		IdentityPropertySchema propertySchema_Name = SchemaProvider.CreateIdentityPropertySchema(val, "Name", "Feature name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeature, string>((Func<IExpFeature, string>)((IExpFeature vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		InstanceProviderBuilder val2 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IExpFeature_DataAccessor_ dynamicStorageSelection_IExpFeature_DataAccessor_ = new _DynamicStorageSelection_IExpFeature_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name, ref dynamicStorageSelection_IExpFeature_DataAccessor_._Name_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IExpFeature_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IExpFeature_Implementation_), typeof(_DynamicStorageSelection_IExpFeature_DataAccessor_), val2);
		InstanceProviderBuilder val3 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IExpFeature_Implementation_ dataOnly_IExpFeature_Implementation_ = new _DataOnly_IExpFeature_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name, ref dataOnly_IExpFeature_Implementation_._Name_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IExpFeature_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val, (TypeImplementationKind)0, typeof(_DataOnly_IExpFeature_Implementation_), typeof(_DataOnly_IExpFeature_Implementation_), val3);
		TypeSchema val4 = SchemaProvider.CreateTypeSchema<IExpFeatureToggle>(string.Empty, schema, (TypeMultiplicityKind)0, typeof(IExpFeature));
		IdentityPropertySchema propertySchema_Name2 = SchemaProvider.CreateIdentityPropertySchema(val4, "Name", "Feature name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeature, string>((Func<IExpFeature, string>)((IExpFeature vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		DataPropertySchema propertySchema_Enabled = SchemaProvider.CreateDataPropertySchema(val4, "Enabled", "Indicates if a feature is enabled.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeatureToggle, bool>((Func<IExpFeatureToggle, bool>)((IExpFeatureToggle vo) => vo.Enabled), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_ActiveFlight = SchemaProvider.CreateDataPropertySchema(val4, "ActiveFlight", "Indicates the active flight of the feature", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeatureToggle, string>((Func<IExpFeatureToggle, string>)((IExpFeatureToggle vo) => vo.ActiveFlight), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), true, (string)null, (DefaultValueProviderInfo)null);
		InstanceProviderBuilder val5 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IExpFeatureToggle_DataAccessor_ dynamicStorageSelection_IExpFeatureToggle_DataAccessor_ = new _DynamicStorageSelection_IExpFeatureToggle_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name2, ref dynamicStorageSelection_IExpFeatureToggle_DataAccessor_._Name_MaterializedValue_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_Enabled, context, ref dynamicStorageSelection_IExpFeatureToggle_DataAccessor_._Enabled_MaterializedValue_, ref dynamicStorageSelection_IExpFeatureToggle_DataAccessor_._Enabled_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_ActiveFlight, context, ref dynamicStorageSelection_IExpFeatureToggle_DataAccessor_._ActiveFlight_MaterializedValue_, ref dynamicStorageSelection_IExpFeatureToggle_DataAccessor_._ActiveFlight_ValueProvider_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IExpFeatureToggle_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val4, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IExpFeatureToggle_Implementation_), typeof(_DynamicStorageSelection_IExpFeatureToggle_DataAccessor_), val5);
		InstanceProviderBuilder val6 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IExpFeatureToggle_Implementation_ dataOnly_IExpFeatureToggle_Implementation_ = new _DataOnly_IExpFeatureToggle_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name2, ref dataOnly_IExpFeatureToggle_Implementation_._Name_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_Enabled, context, ref dataOnly_IExpFeatureToggle_Implementation_._Enabled_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_ActiveFlight, context, ref dataOnly_IExpFeatureToggle_Implementation_._ActiveFlight_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IExpFeatureToggle_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val4, (TypeImplementationKind)0, typeof(_DataOnly_IExpFeatureToggle_Implementation_), typeof(_DataOnly_IExpFeatureToggle_Implementation_), val6);
		TypeSchema val7 = SchemaProvider.CreateTypeSchema<IExpFeatureClient>(string.Empty, schema, (TypeMultiplicityKind)0, typeof(IExpFeatureToggle));
		IdentityPropertySchema propertySchema_Name3 = SchemaProvider.CreateIdentityPropertySchema(val7, "Name", "Feature name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeature, string>((Func<IExpFeature, string>)((IExpFeature vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		DataPropertySchema propertySchema_Enabled2 = SchemaProvider.CreateDataPropertySchema(val7, "Enabled", "Indicates if a feature is enabled.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeatureToggle, bool>((Func<IExpFeatureToggle, bool>)((IExpFeatureToggle vo) => vo.Enabled), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_ActiveFlight2 = SchemaProvider.CreateDataPropertySchema(val7, "ActiveFlight", "Indicates the active flight of the feature", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeatureToggle, string>((Func<IExpFeatureToggle, string>)((IExpFeatureToggle vo) => vo.ActiveFlight), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), true, (string)null, (DefaultValueProviderInfo)null);
		InstanceProviderBuilder val8 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IExpFeatureClient_DataAccessor_ dynamicStorageSelection_IExpFeatureClient_DataAccessor_ = new _DynamicStorageSelection_IExpFeatureClient_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name3, ref dynamicStorageSelection_IExpFeatureClient_DataAccessor_._Name_MaterializedValue_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_Enabled2, context, ref dynamicStorageSelection_IExpFeatureClient_DataAccessor_._Enabled_MaterializedValue_, ref dynamicStorageSelection_IExpFeatureClient_DataAccessor_._Enabled_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_ActiveFlight2, context, ref dynamicStorageSelection_IExpFeatureClient_DataAccessor_._ActiveFlight_MaterializedValue_, ref dynamicStorageSelection_IExpFeatureClient_DataAccessor_._ActiveFlight_ValueProvider_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IExpFeatureClient_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val7, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IExpFeatureClient_Implementation_), typeof(_DynamicStorageSelection_IExpFeatureClient_DataAccessor_), val8);
		InstanceProviderBuilder val9 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IExpFeatureClient_Implementation_ dataOnly_IExpFeatureClient_Implementation_ = new _DataOnly_IExpFeatureClient_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name3, ref dataOnly_IExpFeatureClient_Implementation_._Name_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_Enabled2, context, ref dataOnly_IExpFeatureClient_Implementation_._Enabled_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_ActiveFlight2, context, ref dataOnly_IExpFeatureClient_Implementation_._ActiveFlight_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IExpFeatureClient_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val7, (TypeImplementationKind)0, typeof(_DataOnly_IExpFeatureClient_Implementation_), typeof(_DataOnly_IExpFeatureClient_Implementation_), val9);
		TypeSchema val10 = SchemaProvider.CreateTypeSchema<IExpFeatureDocViewRanking>(string.Empty, schema, (TypeMultiplicityKind)0, typeof(IExpFeature));
		IdentityPropertySchema propertySchema_Name4 = SchemaProvider.CreateIdentityPropertySchema(val10, "Name", "Feature name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeature, string>((Func<IExpFeature, string>)((IExpFeature vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		DataPropertySchema propertySchema_RankingModelId = SchemaProvider.CreateDataPropertySchema(val10, "RankingModelId", string.Empty, (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IExpFeatureDocViewRanking, string>((Func<IExpFeatureDocViewRanking, string>)((IExpFeatureDocViewRanking vo) => vo.RankingModelId), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), true, (string)null, (DefaultValueProviderInfo)null);
		InstanceProviderBuilder val11 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_ dynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_ = new _DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name4, ref dynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_._Name_MaterializedValue_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_RankingModelId, context, ref dynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_._RankingModelId_MaterializedValue_, ref dynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_._RankingModelId_ValueProvider_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val10, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IExpFeatureDocViewRanking_Implementation_), typeof(_DynamicStorageSelection_IExpFeatureDocViewRanking_DataAccessor_), val11);
		InstanceProviderBuilder val12 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IExpFeatureDocViewRanking_Implementation_ dataOnly_IExpFeatureDocViewRanking_Implementation_ = new _DataOnly_IExpFeatureDocViewRanking_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name4, ref dataOnly_IExpFeatureDocViewRanking_Implementation_._Name_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_RankingModelId, context, ref dataOnly_IExpFeatureDocViewRanking_Implementation_._RankingModelId_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IExpFeatureDocViewRanking_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val10, (TypeImplementationKind)0, typeof(_DataOnly_IExpFeatureDocViewRanking_Implementation_), typeof(_DataOnly_IExpFeatureDocViewRanking_Implementation_), val12);
		TypeSchema val13 = SchemaProvider.CreateTypeSchema<IFlight>("Flight structure for staged deployment", schema, (TypeMultiplicityKind)0, (Type)null);
		IdentityPropertySchema propertySchema_Name5 = SchemaProvider.CreateIdentityPropertySchema(val13, "Name", "Flight name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		DataPropertySchema propertySchema_NumberLine = SchemaProvider.CreateDataPropertySchema(val13, "NumberLine", "Number line a flight belongs to", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.NumberLine), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_Enabled3 = SchemaProvider.CreateDataPropertySchema(val13, "Enabled", "Indicates if a flight is enabled.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, bool>((Func<IFlight, bool>)((IFlight vo) => vo.Enabled), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_Rotate = SchemaProvider.CreateDataPropertySchema(val13, "Rotate", "Specifies what rotations should be used for this flight.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.Rotate), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_RotateOn = SchemaProvider.CreateDataPropertySchema(val13, "RotateOn", "Specifies which variants are used to compute a hash for rotation the defaut list is user, tenant", (ValueInfo)(object)new ConcretePrimitiveListInfo<IFlight, string>((Func<IFlight, IList<string>>)((IFlight vo) => vo.RotateOn), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null), true, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_IsCrossWorkload = SchemaProvider.CreateDataPropertySchema(val13, "IsCrossWorkload", "Specifies whether it is a cross workload flight The default is false", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, bool>((Func<IFlight, bool>)((IFlight vo) => vo.IsCrossWorkload), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), true, "false", (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_StartTimeUtc = SchemaProvider.CreateDataPropertySchema(val13, "StartTimeUtc", "Specifies when the flight should become effective in UTC time", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, DateTime>((Func<IFlight, DateTime>)((IFlight vo) => vo.StartTimeUtc), (ICustomPrimitiveValueParser<DateTime>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<DateTime>>)null, (PropertyValueUniquenessRule)0), true, (string)null, (DefaultValueProviderInfo)null);
		InstanceProviderBuilder val14 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IFlight_DataAccessor_ dynamicStorageSelection_IFlight_DataAccessor_ = new _DynamicStorageSelection_IFlight_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name5, ref dynamicStorageSelection_IFlight_DataAccessor_._Name_MaterializedValue_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_NumberLine, context, ref dynamicStorageSelection_IFlight_DataAccessor_._NumberLine_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._NumberLine_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_Enabled3, context, ref dynamicStorageSelection_IFlight_DataAccessor_._Enabled_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._Enabled_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_Rotate, context, ref dynamicStorageSelection_IFlight_DataAccessor_._Rotate_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._Rotate_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<IList<string>>(propertySchema_RotateOn, context, ref dynamicStorageSelection_IFlight_DataAccessor_._RotateOn_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._RotateOn_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_IsCrossWorkload, context, ref dynamicStorageSelection_IFlight_DataAccessor_._IsCrossWorkload_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._IsCrossWorkload_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<DateTime>(propertySchema_StartTimeUtc, context, ref dynamicStorageSelection_IFlight_DataAccessor_._StartTimeUtc_MaterializedValue_, ref dynamicStorageSelection_IFlight_DataAccessor_._StartTimeUtc_ValueProvider_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IFlight_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val13, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IFlight_Implementation_), typeof(_DynamicStorageSelection_IFlight_DataAccessor_), val14);
		InstanceProviderBuilder val15 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IFlight_Implementation_ dataOnly_IFlight_Implementation_ = new _DataOnly_IFlight_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name5, ref dataOnly_IFlight_Implementation_._Name_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_NumberLine, context, ref dataOnly_IFlight_Implementation_._NumberLine_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_Enabled3, context, ref dataOnly_IFlight_Implementation_._Enabled_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_Rotate, context, ref dataOnly_IFlight_Implementation_._Rotate_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_RotateOn, context, ref dataOnly_IFlight_Implementation_._RotateOn_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_IsCrossWorkload, context, ref dataOnly_IFlight_Implementation_._IsCrossWorkload_MaterializedValue_);
			initializer.InitializeForDataOnly<DateTime>(propertySchema_StartTimeUtc, context, ref dataOnly_IFlight_Implementation_._StartTimeUtc_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IFlight_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val13, (TypeImplementationKind)0, typeof(_DataOnly_IFlight_Implementation_), typeof(_DataOnly_IFlight_Implementation_), val15);
		TypeSchema val16 = SchemaProvider.CreateTypeSchema<IFlightAB>("Flight structure for A/B testing", schema, (TypeMultiplicityKind)0, typeof(IFlight));
		IdentityPropertySchema propertySchema_Name6 = SchemaProvider.CreateIdentityPropertySchema(val16, "Name", "Flight name.", (PrimitiveScalarInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.Name), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0));
		DataPropertySchema propertySchema_NumberLine2 = SchemaProvider.CreateDataPropertySchema(val16, "NumberLine", "Number line a flight belongs to", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.NumberLine), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_Enabled4 = SchemaProvider.CreateDataPropertySchema(val16, "Enabled", "Indicates if a flight is enabled.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, bool>((Func<IFlight, bool>)((IFlight vo) => vo.Enabled), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_Rotate2 = SchemaProvider.CreateDataPropertySchema(val16, "Rotate", "Specifies what rotations should be used for this flight.", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, string>((Func<IFlight, string>)((IFlight vo) => vo.Rotate), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_RotateOn2 = SchemaProvider.CreateDataPropertySchema(val16, "RotateOn", "Specifies which variants are used to compute a hash for rotation the defaut list is user, tenant", (ValueInfo)(object)new ConcretePrimitiveListInfo<IFlight, string>((Func<IFlight, IList<string>>)((IFlight vo) => vo.RotateOn), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null), true, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_IsCrossWorkload2 = SchemaProvider.CreateDataPropertySchema(val16, "IsCrossWorkload", "Specifies whether it is a cross workload flight The default is false", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, bool>((Func<IFlight, bool>)((IFlight vo) => vo.IsCrossWorkload), (ICustomPrimitiveValueParser<bool>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<bool>>)null, (PropertyValueUniquenessRule)0), true, "false", (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_StartTimeUtc2 = SchemaProvider.CreateDataPropertySchema(val16, "StartTimeUtc", "Specifies when the flight should become effective in UTC time", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlight, DateTime>((Func<IFlight, DateTime>)((IFlight vo) => vo.StartTimeUtc), (ICustomPrimitiveValueParser<DateTime>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<DateTime>>)null, (PropertyValueUniquenessRule)0), true, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_EndTimeUtc = SchemaProvider.CreateDataPropertySchema(val16, "EndTimeUtc", "Specifies when the flight should be disabled in UTC time", (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlightAB, DateTime>((Func<IFlightAB, DateTime>)((IFlightAB vo) => vo.EndTimeUtc), (ICustomPrimitiveValueParser<DateTime>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<DateTime>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		DataPropertySchema propertySchema_RotationSeed = SchemaProvider.CreateDataPropertySchema(val16, "RotationSeed", string.Empty, (ValueInfo)(object)new ConcretePrimitiveScalarInfo<IFlightAB, string>((Func<IFlightAB, string>)((IFlightAB vo) => vo.RotationSeed), (ICustomPrimitiveValueParser<string>)null, (object)null, (IEnumerable<ICustomPrimitiveValueValidator<string>>)null, (PropertyValueUniquenessRule)0), false, (string)null, (DefaultValueProviderInfo)null);
		InstanceProviderBuilder val17 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DynamicStorageSelection_IFlightAB_DataAccessor_ dynamicStorageSelection_IFlightAB_DataAccessor_ = new _DynamicStorageSelection_IFlightAB_DataAccessor_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name6, ref dynamicStorageSelection_IFlightAB_DataAccessor_._Name_MaterializedValue_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_NumberLine2, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._NumberLine_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._NumberLine_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_Enabled4, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._Enabled_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._Enabled_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_Rotate2, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._Rotate_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._Rotate_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<IList<string>>(propertySchema_RotateOn2, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._RotateOn_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._RotateOn_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<bool>(propertySchema_IsCrossWorkload2, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._IsCrossWorkload_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._IsCrossWorkload_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<DateTime>(propertySchema_StartTimeUtc2, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._StartTimeUtc_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._StartTimeUtc_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<DateTime>(propertySchema_EndTimeUtc, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._EndTimeUtc_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._EndTimeUtc_ValueProvider_);
			initializer.InitializeForDynamicStorageSelection<string>(propertySchema_RotationSeed, context, ref dynamicStorageSelection_IFlightAB_DataAccessor_._RotationSeed_MaterializedValue_, ref dynamicStorageSelection_IFlightAB_DataAccessor_._RotationSeed_ValueProvider_);
			return (IVariantObjectInstanceProvider)(object)dynamicStorageSelection_IFlightAB_DataAccessor_;
		};
		SchemaProvider.CreateTypeImplementation("DynamicStorageSelection", "Hybrid implementation which dynamically chooses value storage and retrieval based on sizes of variant spaces", val16, (TypeImplementationKind)3, typeof(_DynamicStorageSelection_IFlightAB_Implementation_), typeof(_DynamicStorageSelection_IFlightAB_DataAccessor_), val17);
		InstanceProviderBuilder val18 = (InstanceProviderBuilder)delegate(ICollection<VariantFilter> context, IObjectDataInitializer initializer)
		{
			_DataOnly_IFlightAB_Implementation_ dataOnly_IFlightAB_Implementation_ = new _DataOnly_IFlightAB_Implementation_();
			initializer.InitializeIdentityValue<string>(propertySchema_Name6, ref dataOnly_IFlightAB_Implementation_._Name_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_NumberLine2, context, ref dataOnly_IFlightAB_Implementation_._NumberLine_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_Enabled4, context, ref dataOnly_IFlightAB_Implementation_._Enabled_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_Rotate2, context, ref dataOnly_IFlightAB_Implementation_._Rotate_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_RotateOn2, context, ref dataOnly_IFlightAB_Implementation_._RotateOn_MaterializedValue_);
			initializer.InitializeForDataOnly<bool>(propertySchema_IsCrossWorkload2, context, ref dataOnly_IFlightAB_Implementation_._IsCrossWorkload_MaterializedValue_);
			initializer.InitializeForDataOnly<DateTime>(propertySchema_StartTimeUtc2, context, ref dataOnly_IFlightAB_Implementation_._StartTimeUtc_MaterializedValue_);
			initializer.InitializeForDataOnly<DateTime>(propertySchema_EndTimeUtc, context, ref dataOnly_IFlightAB_Implementation_._EndTimeUtc_MaterializedValue_);
			initializer.InitializeForDataOnly<string>(propertySchema_RotationSeed, context, ref dataOnly_IFlightAB_Implementation_._RotationSeed_MaterializedValue_);
			return (IVariantObjectInstanceProvider)(object)dataOnly_IFlightAB_Implementation_;
		};
		SchemaProvider.CreateTypeImplementation("DataOnly", "Implementation with a fully materialized and context-unaware state initialized at data source loading time", val16, (TypeImplementationKind)0, typeof(_DataOnly_IFlightAB_Implementation_), typeof(_DataOnly_IFlightAB_Implementation_), val18);
	}
}
