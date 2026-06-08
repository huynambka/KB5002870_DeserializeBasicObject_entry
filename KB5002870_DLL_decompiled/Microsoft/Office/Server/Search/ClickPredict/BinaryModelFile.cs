using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Search.ClickPredict.Features;

namespace Microsoft.Office.Server.Search.ClickPredict;

public abstract class BinaryModelFile
{
	private class StreamingFeature : IReadOnlyFeature
	{
		private IReadOnlyFeature sourceFeature;

		private BinaryReader reader;

		private long position;

		private int valueCount;

		public int Id => sourceFeature.Id;

		public string Name => sourceFeature.Name;

		public int ValueCount => valueCount;

		public StreamingFeature(IReadOnlyFeature sourceFeature, BinaryReader reader, long position, int valueCount)
		{
			this.sourceFeature = sourceFeature;
			this.reader = reader;
			this.position = position;
			this.valueCount = valueCount;
		}

		public IEnumerable<FeatureValue<object>> GetValues()
		{
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return sourceFeature.StreamValues(reader);
		}

		public IEnumerable<SerializedFeatureValue> GetSerializedValues()
		{
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return sourceFeature.StreamSerializedValues(reader);
		}

		public IEnumerable<NamedFeatureValue> GetNamedValues()
		{
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return sourceFeature.StreamNamedValues(reader);
		}

		public void ReadFromBinary(BinaryReader reader)
		{
			throw new NotSupportedException();
		}

		public void WriteToBinary(BinaryWriter writer)
		{
			throw new NotSupportedException();
		}

		public IEnumerable<SerializedFeatureValue> StreamSerializedValues(BinaryReader reader)
		{
			return sourceFeature.StreamSerializedValues(reader);
		}

		public IEnumerable<NamedFeatureValue> StreamNamedValues(BinaryReader reader)
		{
			return sourceFeature.StreamNamedValues(reader);
		}

		public IEnumerable<FeatureValue<object>> StreamValues(BinaryReader reader)
		{
			return sourceFeature.StreamValues(reader);
		}
	}

	private const int modelFileVersion = 20091209;

	private const int differenceFileVersion = 288526071;

	private static List<int> supportedVersions = new List<int>(new int[2] { 20090615, 20091021 });

	private static byte[] paramsHeader = new byte[4] { 80, 65, 82, 83 };

	private static byte[] statsHeader = new byte[4] { 83, 84, 65, 84 };

	private static byte[] refsHeader = new byte[4] { 82, 69, 70, 83 };

	private static byte[] featuresHeader = new byte[4] { 70, 69, 65, 84 };

	private static bool ReadAndCheckSectionHeader(BinaryReader reader, byte[] expectedHeader)
	{
		byte[] array = reader.ReadBytes(expectedHeader.Length);
		if (array.Length != expectedHeader.Length)
		{
			return false;
		}
		return array.Select((byte b, int i) => b == expectedHeader[i]).All((bool b) => b);
	}

	private static void WriteModelParameters(BinaryWriter writer, ModelParameters parameters)
	{
		writer.Write(4);
		writer.Write("FeatureRemovalAge");
		writer.Write(2);
		writer.Write(parameters.FeatureValueRemovalAge);
		writer.Write("MaxTimeDifference");
		writer.Write(2);
		writer.Write(parameters.MaxTimeDifference);
		writer.Write("NoiseRatio");
		writer.Write(8);
		writer.Write(parameters.NoiseRatio);
		writer.Write("TauSquared");
		writer.Write(8);
		writer.Write(parameters.TauSquared);
	}

	private static void ReadModelParameters(BinaryReader reader, ModelParameters parameters, int fileVersion)
	{
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string text = reader.ReadString();
			int num2 = ((fileVersion <= 20091021) ? (-1) : reader.ReadInt32());
			switch (text)
			{
			case "FeatureRemovalAge":
				parameters.FeatureValueRemovalAge = reader.ReadUInt16();
				continue;
			case "MaxTimeDifference":
				parameters.MaxTimeDifference = reader.ReadUInt16();
				continue;
			case "NoiseRatio":
				parameters.NoiseRatio = reader.ReadDouble();
				continue;
			case "TauSquared":
				parameters.TauSquared = reader.ReadDouble();
				continue;
			}
			if (num2 >= 0)
			{
				reader.ReadBytes(num2);
				continue;
			}
			throw new ModelLoadException($"Unrecognized model parameter '{text}'.");
		}
	}

	private static ModelParameters ReadModelParameters(BinaryReader reader, int fileVersion)
	{
		ModelParameters modelParameters = new ModelParameters();
		ReadModelParameters(reader, modelParameters, fileVersion);
		return modelParameters;
	}

	private static IFeature<TData> FindFeature<TData>(IFeature<TData>[] features, int featureId, string featureName, FeatureLoadMatchType matchType)
	{
		return matchType switch
		{
			FeatureLoadMatchType.MatchId => features.Where((IFeature<TData> feature) => feature.Id == featureId).FirstOrDefault(), 
			FeatureLoadMatchType.MatchName => features.Where((IFeature<TData> feature) => feature.Name == featureName).FirstOrDefault(), 
			FeatureLoadMatchType.MatchNameAndId => features.Where((IFeature<TData> feature) => feature.Id == featureId && feature.Name == featureName).FirstOrDefault(), 
			_ => throw new ArgumentException("Invalid match type.", "matchType"), 
		};
	}

	private static IFeatureDifference FindFeatureDifference(IFeatureDifference[] features, int featureId, string featureName, FeatureLoadMatchType matchType)
	{
		return matchType switch
		{
			FeatureLoadMatchType.MatchId => features.Where((IFeatureDifference feature) => feature.Id == featureId).FirstOrDefault(), 
			FeatureLoadMatchType.MatchName => features.Where((IFeatureDifference feature) => feature.Name == featureName).FirstOrDefault(), 
			FeatureLoadMatchType.MatchNameAndId => features.Where((IFeatureDifference feature) => feature.Id == featureId && feature.Name == featureName).FirstOrDefault(), 
			_ => throw new ArgumentException("Invalid match type.", "matchType"), 
		};
	}

	private static Type LookupTypeInPreviousNamespace(Assembly assembly, string typeName)
	{
		if (typeName.StartsWith("MicrosoftResearch.ClickPredict", StringComparison.Ordinal))
		{
			string name = typeName.Replace("MicrosoftResearch.ClickPredict", "Microsoft.ClickPredict");
			return assembly.GetType(name);
		}
		return null;
	}

	private static void TypeSerializer_TypeLookup(object sender, TypeLookupEventArgs e)
	{
		Type type = LookupTypeInPreviousNamespace(e.Assembly, e.TypeName);
		if (type != null)
		{
			e.Type = type;
		}
	}

	private static bool IsModelFileSupported(int version)
	{
		if (version != 20091209)
		{
			return supportedVersions.Contains(version);
		}
		return true;
	}

	private static bool IsPreviousModelFileVersion(int version)
	{
		return supportedVersions.Contains(version);
	}

	public static bool IsModel(string fileName)
	{
		BinaryReader binaryReader = new BinaryReader(new FileStream(fileName, FileMode.Open, FileAccess.Read));
		int num = binaryReader.ReadInt32();
		bool result = num == 20091209 || num == 20090615 || num == 20091021;
		binaryReader.Close();
		return result;
	}

	public static void WriteModel<TData>(Stream stream, ProbitModel<TData> model)
	{
		BinaryWriter binaryWriter = new BinaryWriter(new NonClosingStream(stream));
		binaryWriter.Write(20091209);
		binaryWriter.Write(paramsHeader);
		WriteModelParameters(binaryWriter, model.Parameters);
		binaryWriter.Write(statsHeader);
		model.TrainingStatistics.WriteBinary(binaryWriter);
		binaryWriter.Write(refsHeader);
		Assembly clickPredictAssembly = Assembly.GetExecutingAssembly();
		IEnumerable<Assembly> assemblies = model.Features.Select((IFeature<TData> feature3) => TypeSerializer.GetTypeParameterAssemblies(feature3.GetType()).AsEnumerable()).Aggregate((IEnumerable<Assembly> c1, IEnumerable<Assembly> c2) => c1.Concat(c2));
		List<Assembly> list = (from asm in TypeSerializer.GetLocalReferencesOfAssemblies(TypeSerializer.GetUniqueAssemblies(assemblies))
			where asm.FullName != clickPredictAssembly.FullName
			select asm).ToList();
		binaryWriter.Write(list.Count);
		foreach (Assembly item in list)
		{
			TypeSerializer.WriteAssembly(binaryWriter, item);
		}
		TypeSerializer.WriteType(binaryWriter, typeof(TData));
		binaryWriter.Write(featuresHeader);
		binaryWriter.Write(model.Features.Length);
		IFeature<TData>[] features = model.Features;
		foreach (IFeature<TData> feature in features)
		{
			binaryWriter.Write(feature.Id);
			binaryWriter.Write(feature.Name);
			TypeSerializer.WriteType(binaryWriter, feature.GetType());
		}
		IFeature<TData>[] features2 = model.Features;
		foreach (IFeature<TData> feature2 in features2)
		{
			feature2.WriteToBinary(binaryWriter);
		}
		binaryWriter.Flush();
	}

	private static ProbitModel<TData> ReadModel<TData>(Stream stream, IEnumerable<IFeature<TData>> availableFeatures, FeatureLoadMatchType matchType, bool requireAllFeatures)
	{
		IFeature<TData>[] array = availableFeatures.ToArray();
		BinaryReader binaryReader = new BinaryReader(new NonClosingStream(stream));
		int num = binaryReader.ReadInt32();
		if (!IsModelFileSupported(num))
		{
			throw new ModelVersionException(num);
		}
		if (!ReadAndCheckSectionHeader(binaryReader, paramsHeader))
		{
			throw new ModelLoadException("Expected parameters section header.");
		}
		ModelParameters parameters = ReadModelParameters(binaryReader, num);
		if (!ReadAndCheckSectionHeader(binaryReader, statsHeader))
		{
			throw new ModelLoadException("Expected training statistics section header.");
		}
		PredictionStatistics trainingStatistics = PredictionStatistics.ReadBinary(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, refsHeader))
		{
			throw new ModelLoadException("Expected assembly references section header.");
		}
		int num2 = binaryReader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			TypeSerializer.SkipAssembly(binaryReader);
		}
		TypeSerializer.SkipType(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, featuresHeader))
		{
			throw new ModelLoadException("Expected features section header.");
		}
		int num3 = binaryReader.ReadInt32();
		if (requireAllFeatures && num3 != array.Length)
		{
			throw new ModelLoadException("Model file does not contain all required features.");
		}
		IFeature<TData>[] array2 = new IFeature<TData>[num3];
		for (int j = 0; j < num3; j++)
		{
			int num4 = binaryReader.ReadInt32();
			string text = binaryReader.ReadString();
			TypeSerializer.SkipType(binaryReader);
			IFeature<TData> feature = FindFeature(array, num4, text, matchType);
			if (feature == null)
			{
				throw new ModelLoadException(string.Format(CultureInfo.InvariantCulture, "Feature {0} with id {1} is not available.", new object[2] { text, num4 }));
			}
			array2[j] = feature;
		}
		IFeature<TData>[] array3 = array2;
		foreach (IFeature<TData> feature2 in array3)
		{
			feature2.ReadFromBinary(binaryReader);
		}
		ProbitModel<TData> probitModel = new ProbitModel<TData>(parameters, array2);
		probitModel.TrainingStatistics = trainingStatistics;
		return probitModel;
	}

	public static void ReadModel<TData>(Stream stream, ProbitModel<TData> model, FeatureLoadMatchType matchType)
	{
		ProbitModel<TData> probitModel = ReadModel(stream, model.Features, matchType, requireAllFeatures: true);
		model.Parameters = probitModel.Parameters;
		model.TrainingStatistics = probitModel.TrainingStatistics;
	}

	public static void ReadModel<TData>(Stream stream, ProbitModel<TData> model)
	{
		ReadModel(stream, model, FeatureLoadMatchType.MatchName);
	}

	public static ProbitModel<TData> ReadModel<TData>(Stream stream, IEnumerable<IFeature<TData>> availableFeatures, FeatureLoadMatchType matchType)
	{
		return ReadModel(stream, availableFeatures, matchType, requireAllFeatures: false);
	}

	public static ProbitModel<TData> ReadModel<TData>(Stream stream, IEnumerable<IFeature<TData>> availableFeatures)
	{
		return ReadModel(stream, availableFeatures, FeatureLoadMatchType.MatchName);
	}

	public static ReadOnlyProbitModel ReadStreamingModel(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(new NonClosingStream(stream));
		int num = binaryReader.ReadInt32();
		if (!IsModelFileSupported(num))
		{
			throw new ModelVersionException(num);
		}
		if (!ReadAndCheckSectionHeader(binaryReader, paramsHeader))
		{
			throw new ModelLoadException("Expected parameters section header.");
		}
		ModelParameters parameters = ReadModelParameters(binaryReader, num);
		if (!ReadAndCheckSectionHeader(binaryReader, statsHeader))
		{
			throw new ModelLoadException("Expected training statistics section header.");
		}
		PredictionStatistics trainingStatistics = PredictionStatistics.ReadBinary(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, refsHeader))
		{
			throw new ModelLoadException("Expected assembly references section header.");
		}
		int num2 = binaryReader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			TypeSerializer.ReadAndLoadAssembly(binaryReader);
		}
		TypeSerializer.SkipType(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, featuresHeader))
		{
			throw new ModelLoadException("Expected features section header.");
		}
		int num3 = binaryReader.ReadInt32();
		IReadOnlyFeature[] array = new IReadOnlyFeature[num3];
		if (IsPreviousModelFileVersion(num))
		{
			TypeSerializer.TypeLookup += TypeSerializer_TypeLookup;
		}
		for (int j = 0; j < num3; j++)
		{
			int num4 = binaryReader.ReadInt32();
			string text = binaryReader.ReadString();
			Type type = TypeSerializer.ReadType(binaryReader);
			IReadOnlyFeature readOnlyFeature = Activator.CreateInstance(type, num4, text) as IReadOnlyFeature;
			array[j] = readOnlyFeature;
		}
		if (IsPreviousModelFileVersion(num))
		{
			TypeSerializer.TypeLookup -= TypeSerializer_TypeLookup;
		}
		IReadOnlyFeature[] array2 = new IReadOnlyFeature[num3];
		for (int k = 0; k < num3; k++)
		{
			IReadOnlyFeature readOnlyFeature2 = array[k];
			long position = binaryReader.BaseStream.Position;
			int valueCount = readOnlyFeature2.StreamSerializedValues(binaryReader).Count();
			StreamingFeature streamingFeature = new StreamingFeature(readOnlyFeature2, binaryReader, position, valueCount);
			array2[k] = streamingFeature;
		}
		return new ReadOnlyProbitModel(parameters, array2, trainingStatistics);
	}

	public static ReadOnlyProbitModel ReadOnlyModel(Stream stream)
	{
		BinaryReader binaryReader = new BinaryReader(new NonClosingStream(stream));
		int num = binaryReader.ReadInt32();
		if (!IsModelFileSupported(num))
		{
			throw new ModelVersionException(num);
		}
		if (!ReadAndCheckSectionHeader(binaryReader, paramsHeader))
		{
			throw new ModelLoadException("Expected parameters section header.");
		}
		ModelParameters parameters = ReadModelParameters(binaryReader, num);
		if (!ReadAndCheckSectionHeader(binaryReader, statsHeader))
		{
			throw new ModelLoadException("Expected training statistics section header.");
		}
		PredictionStatistics trainingStatistics = PredictionStatistics.ReadBinary(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, refsHeader))
		{
			throw new ModelLoadException("Expected assembly references section header.");
		}
		int num2 = binaryReader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			TypeSerializer.ReadAndLoadAssembly(binaryReader);
		}
		TypeSerializer.SkipType(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, featuresHeader))
		{
			throw new ModelLoadException("Expected features section header.");
		}
		int num3 = binaryReader.ReadInt32();
		IReadOnlyFeature[] array = new IReadOnlyFeature[num3];
		for (int j = 0; j < num3; j++)
		{
			int num4 = binaryReader.ReadInt32();
			string text = binaryReader.ReadString();
			Type type = TypeSerializer.ReadType(binaryReader);
			IReadOnlyFeature readOnlyFeature = Activator.CreateInstance(type, num4, text) as IReadOnlyFeature;
			array[j] = readOnlyFeature;
		}
		IReadOnlyFeature[] array2 = array;
		foreach (IReadOnlyFeature readOnlyFeature2 in array2)
		{
			readOnlyFeature2.ReadFromBinary(binaryReader);
		}
		return new ReadOnlyProbitModel(parameters, array, trainingStatistics);
	}

	public static void WriteModelDifference(Stream stream, ProbitModelDifference difference)
	{
		BinaryWriter binaryWriter = new BinaryWriter(new NonClosingStream(stream));
		binaryWriter.Write(288526071);
		binaryWriter.Write(statsHeader);
		difference.TrainingStatistics.WriteBinary(binaryWriter);
		binaryWriter.Write(featuresHeader);
		binaryWriter.Write(difference.Features.Length);
		IFeatureDifference[] features = difference.Features;
		foreach (IFeatureDifference featureDifference in features)
		{
			binaryWriter.Write(featureDifference.Id);
			binaryWriter.Write(featureDifference.Name);
		}
		IFeatureDifference[] features2 = difference.Features;
		foreach (IFeatureDifference featureDifference2 in features2)
		{
			featureDifference2.WriteToBinary(binaryWriter);
		}
	}

	public static ProbitModelDifference ReadModelDifference(Stream stream, IEnumerable<IFeatureDifference> availableFeatures, FeatureLoadMatchType matchType)
	{
		BinaryReader binaryReader = new BinaryReader(new NonClosingStream(stream));
		IFeatureDifference[] features = availableFeatures.ToArray();
		int num = binaryReader.ReadInt32();
		if (num != 288526071)
		{
			throw new ModelVersionException(num);
		}
		if (!ReadAndCheckSectionHeader(binaryReader, statsHeader))
		{
			throw new ModelLoadException("Expected training statistics section header.");
		}
		PredictionStatistics trainingStatistics = PredictionStatistics.ReadBinary(binaryReader);
		if (!ReadAndCheckSectionHeader(binaryReader, featuresHeader))
		{
			throw new ModelLoadException("Expected features section header.");
		}
		int num2 = binaryReader.ReadInt32();
		IFeatureDifference[] array = new IFeatureDifference[num2];
		for (int i = 0; i < num2; i++)
		{
			int num3 = binaryReader.ReadInt32();
			string text = binaryReader.ReadString();
			IFeatureDifference featureDifference = FindFeatureDifference(features, num3, text, matchType);
			if (featureDifference == null)
			{
				throw new ModelLoadException(string.Format(CultureInfo.InvariantCulture, "Feature {0} with id {1} is not available.", new object[2] { text, num3 }));
			}
			array[i] = featureDifference;
		}
		IFeatureDifference[] array2 = array;
		foreach (IFeatureDifference featureDifference2 in array2)
		{
			featureDifference2.ReadFromBinary(binaryReader);
		}
		return new ProbitModelDifference(array, trainingStatistics);
	}

	public static ProbitModelDifference ReadModelDifference(Stream stream, IEnumerable<IFeatureDifference> availableFeatures)
	{
		return ReadModelDifference(stream, availableFeatures, FeatureLoadMatchType.MatchName);
	}

	public static void SaveModel<TData>(string fileName, ProbitModel<TData> model)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Create);
		WriteModel(fileStream, model);
		fileStream.Close();
	}

	public static void LoadModel<TData>(string fileName, ProbitModel<TData> model, FeatureLoadMatchType matchType)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
		ReadModel(fileStream, model, matchType);
		fileStream.Close();
	}

	public static void LoadModel<TData>(string fileName, ProbitModel<TData> model)
	{
		LoadModel(fileName, model, FeatureLoadMatchType.MatchName);
	}

	public static ProbitModel<TData> LoadModel<TData>(string fileName, IEnumerable<IFeature<TData>> availableFeatures, FeatureLoadMatchType matchType)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
		ProbitModel<TData> result = ReadModel(fileStream, availableFeatures, matchType);
		fileStream.Close();
		return result;
	}

	public static ProbitModel<TData> LoadModel<TData>(string fileName, IEnumerable<IFeature<TData>> availableFeatures)
	{
		return LoadModel(fileName, availableFeatures, FeatureLoadMatchType.MatchName);
	}

	public static ProbitModel<TData> LoadModel<TData, TFeatures>(string fileName, ModelBuilder<TFeatures> modelBuilder, FeatureLoadMatchType matchType)
	{
		IFeature<TData>[] availableFeatures = ((!(typeof(TData) == typeof(TFeatures))) ? modelBuilder.GetFeatures<TData>() : (from feature in modelBuilder.GetFeatures()
			select feature as IFeature<TData>).ToArray());
		return LoadModel(fileName, availableFeatures, matchType);
	}

	public static ProbitModel<TData> LoadModel<TData, TFeatures>(string fileName, ModelBuilder<TFeatures> modelBuilder)
	{
		return LoadModel<TData, TFeatures>(fileName, modelBuilder, FeatureLoadMatchType.MatchName);
	}

	public static ReadOnlyProbitModel LoadReadOnlyModel(string fileName)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
		ReadOnlyProbitModel result = ReadOnlyModel(fileStream);
		fileStream.Close();
		return result;
	}

	public static ReadOnlyProbitModel LoadStreamingModel(string fileName)
	{
		FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
		return ReadStreamingModel(stream);
	}

	public static void SaveModelDifference(string fileName, ProbitModelDifference difference)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Create);
		WriteModelDifference(fileStream, difference);
		fileStream.Close();
	}

	public static ProbitModelDifference LoadModelDifference(string fileName, IEnumerable<IFeatureDifference> availableFeatures, FeatureLoadMatchType matchType)
	{
		FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
		ProbitModelDifference result = ReadModelDifference(fileStream, availableFeatures, matchType);
		fileStream.Close();
		return result;
	}

	public static ProbitModelDifference LoadModelDifference(string fileName, IEnumerable<IFeatureDifference> availableFeatures)
	{
		return LoadModelDifference(fileName, availableFeatures, FeatureLoadMatchType.MatchName);
	}
}
