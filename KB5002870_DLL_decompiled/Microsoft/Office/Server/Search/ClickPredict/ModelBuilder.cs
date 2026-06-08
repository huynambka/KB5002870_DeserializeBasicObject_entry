using System.Collections.Generic;
using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class ModelBuilder<TFeatures>
{
	private FeatureCompiler<TFeatures> compiler = new FeatureCompiler<TFeatures>();

	public double PriorClickProbability { get; set; }

	public double NoiseRatio { get; set; }

	public double ShrinkageEpsilon { get; set; }

	public double TauSquared { get; set; }

	public ushort FeatureValueRemovalAge { get; set; }

	public ushort MaxTimeDifference { get; set; }

	public int AdditionsBetweenShrink { get; set; }

	public int BiasFeatureId { get; set; }

	public ModelBuilder()
	{
		PriorClickProbability = 0.5;
		NoiseRatio = 1.0;
		ShrinkageEpsilon = 0.0001;
		TauSquared = 0.0;
		FeatureValueRemovalAge = 0;
		MaxTimeDifference = ushort.MaxValue;
		AdditionsBetweenShrink = 100000;
		BiasFeatureId = 0;
	}

	public string[] GetFeatureNames<TData>()
	{
		return compiler.GetStaticFeatureNames<TData>();
	}

	public string[] GetFeatureNames()
	{
		return compiler.InstanceFeatureNames;
	}

	public IFeature<TData>[] GetFeatures<TData>(IEnumerable<string> featureNames)
	{
		return compiler.CompileStaticFeatures<TData>(featureNames, PriorClickProbability, NoiseRatio, AdditionsBetweenShrink, ShrinkageEpsilon, BiasFeatureId);
	}

	public IFeature<TData>[] GetFeatures<TData>()
	{
		return GetFeatures<TData>(GetFeatureNames<TData>());
	}

	public IDeltaFeature<TData>[] GetDeltaFeatures<TData>(IEnumerable<string> featureNames)
	{
		return compiler.CompileStaticDeltaFeatures<TData>(featureNames, PriorClickProbability, NoiseRatio, AdditionsBetweenShrink, ShrinkageEpsilon, BiasFeatureId);
	}

	public IDeltaFeature<TData>[] GetDeltaFeatures<TData>()
	{
		return GetDeltaFeatures<TData>(GetFeatureNames<TData>());
	}

	public IFeature<TFeatures>[] GetFeatures(IEnumerable<string> featureNames)
	{
		return compiler.CompileInstanceFeatures(featureNames, PriorClickProbability, NoiseRatio, AdditionsBetweenShrink, ShrinkageEpsilon, BiasFeatureId);
	}

	public IFeature<TFeatures>[] GetFeatures()
	{
		return GetFeatures(GetFeatureNames());
	}

	public ProbitModel<TData> BuildModel<TData>(IEnumerable<string> featureNames)
	{
		IFeature<TData>[] features = GetFeatures<TData>(featureNames);
		ModelParameters modelParameters = new ModelParameters();
		modelParameters.FeatureValueRemovalAge = FeatureValueRemovalAge;
		modelParameters.MaxTimeDifference = MaxTimeDifference;
		modelParameters.NoiseRatio = NoiseRatio;
		modelParameters.TauSquared = TauSquared;
		ModelParameters parameters = modelParameters;
		return new ProbitModel<TData>(parameters, features);
	}

	public ProbitModel<TFeatures> BuildModel(IEnumerable<string> featureNames)
	{
		IFeature<TFeatures>[] features = GetFeatures(featureNames);
		ModelParameters modelParameters = new ModelParameters();
		modelParameters.FeatureValueRemovalAge = FeatureValueRemovalAge;
		modelParameters.MaxTimeDifference = MaxTimeDifference;
		modelParameters.NoiseRatio = NoiseRatio;
		modelParameters.TauSquared = TauSquared;
		ModelParameters parameters = modelParameters;
		return new ProbitModel<TFeatures>(parameters, features);
	}

	public DeltaProbitModel<TData> BuildDeltaModel<TData>(IEnumerable<string> featureNames)
	{
		IDeltaFeature<TData>[] deltaFeatures = GetDeltaFeatures<TData>(featureNames);
		ModelParameters modelParameters = new ModelParameters();
		modelParameters.FeatureValueRemovalAge = FeatureValueRemovalAge;
		modelParameters.MaxTimeDifference = MaxTimeDifference;
		modelParameters.NoiseRatio = NoiseRatio;
		modelParameters.TauSquared = TauSquared;
		ModelParameters parameters = modelParameters;
		return new DeltaProbitModel<TData>(parameters, deltaFeatures);
	}
}
