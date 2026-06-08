using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Office.Server.Search.ClickPredict.Collections;
using Microsoft.Office.Server.Search.ClickPredict.Features;
using Microsoft.Office.Server.Search.ClickPredict.Gaussians;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class FeatureCompiler<TFeatures>
{
	private class StaticMethodFeature
	{
		public MethodInfo Method { get; private set; }

		public int Id { get; private set; }

		public string Name { get; private set; }

		public StaticMethodFeature(MethodInfo method)
		{
			object[] customAttributes = method.GetCustomAttributes(typeof(FeatureFunctionAttribute), inherit: false);
			FeatureFunctionAttribute featureFunctionAttribute = (FeatureFunctionAttribute)customAttributes[0];
			Name = (string.IsNullOrEmpty(featureFunctionAttribute.Name) ? method.Name : featureFunctionAttribute.Name);
			Method = method;
			if (method.GetParameters().Length != 1)
			{
				throw new InvalidFeatureException(string.Format(CultureInfo.InvariantCulture, "Feature function {0} must take exactly one argument.", new object[1] { Name }));
			}
			Id = featureFunctionAttribute.Id;
		}
	}

	private StaticMethodFeature[] staticMethodFeatures;

	private MemberInfo[] instanceFeatures;

	public string[] InstanceFeatureNames => instanceFeatures.Select((MemberInfo member) => member.Name).ToArray();

	public FeatureCompiler()
	{
		Type typeFromHandle = typeof(TFeatures);
		staticMethodFeatures = (from mi in typeFromHandle.GetMethods(BindingFlags.Static | BindingFlags.Public)
			where mi.GetCustomAttributes(typeof(FeatureFunctionAttribute), inherit: false).Length > 0
			select new StaticMethodFeature(mi)).ToArray();
		IEnumerable<MemberInfo> second = (from prop in typeFromHandle.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where prop.CanRead
			select prop).Select((Func<PropertyInfo, MemberInfo>)((PropertyInfo prop) => prop));
		IEnumerable<MemberInfo> first = ((IEnumerable<FieldInfo>)typeFromHandle.GetFields(BindingFlags.Instance | BindingFlags.Public)).Select((Func<FieldInfo, MemberInfo>)((FieldInfo field) => field));
		instanceFeatures = (from member in first.Concat(second)
			orderby member.Name
			select member).ToArray();
	}

	private IFeature<TData>[] CompileStaticFeaturesNoBias<TData>(IEnumerable<string> featuresToCompile, IGaussianShrinkageOps shrinkageOps, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		bool flag = false;
		bool flag2 = false;
		IFeature<TData>[] array2 = new IFeature<TData>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string featureName = array[i];
			StaticMethodFeature staticMethodFeature = staticMethodFeatures.Where((StaticMethodFeature def) => def.Name == featureName).FirstOrDefault();
			if (staticMethodFeature == null)
			{
				throw new FeatureNotAvailableException(string.Format(CultureInfo.InvariantCulture, "Feature {0} is not available.", new object[1] { featureName }), featureName);
			}
			MethodInfo method = staticMethodFeature.Method;
			int num = staticMethodFeature.Id;
			if (num < 0)
			{
				if (flag2)
				{
					throw new CompileFeaturesException("You cannot use a mixture of user-defined and automatically generated feature IDs.");
				}
				flag = true;
				num = i + 1;
				if (num >= biasFeatureId && biasFeatureId > 0)
				{
					num++;
				}
			}
			else
			{
				if (flag)
				{
					throw new CompileFeaturesException("You cannot use a mixture of user-defined and automatically generated feature IDs.");
				}
				flag2 = true;
				if (num == biasFeatureId)
				{
					throw new CompileFeaturesException(string.Format(CultureInfo.InvariantCulture, "Feature {0} has the same id as the bias feature (id = {1}).", new object[2] { featureName, num }));
				}
			}
			Type[] array3 = (from param in method.GetParameters()
				select param.ParameterType).ToArray();
			if (array3.Length != 1 || array3[0] != typeof(TData))
			{
				throw new CompileFeaturesException(string.Format(CultureInfo.InvariantCulture, "Input type for feature {0} is not {1}.", new object[2]
				{
					featureName,
					typeof(TData).FullName
				}));
			}
			LargeFeatureAttribute largeFeatureAttribute = (from attr in method.GetCustomAttributes(typeof(LargeFeatureAttribute), inherit: true)
				select (LargeFeatureAttribute)attr).FirstOrDefault();
			Type type;
			NewExpression newExpression;
			if (largeFeatureAttribute != null)
			{
				type = typeof(LargeCloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(method.ReturnType, typeof(GaussianWithTime));
				ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(int) });
				newExpression = Expression.New(constructor, Expression.Constant(largeFeatureAttribute.DictionaryCount));
			}
			else
			{
				type = typeof(CloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(method.ReturnType, typeof(GaussianWithTime));
				newExpression = Expression.New(type);
			}
			Type type2 = typeof(Func<int, int>).GetGenericTypeDefinition().MakeGenericType(typeof(TData), method.ReturnType);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TData), "x");
			MethodCallExpression body = Expression.Call(method, parameterExpression);
			LambdaExpression lambdaExpression = Expression.Lambda(body, parameterExpression);
			Type type3 = typeof(DictionaryFeature<int, int, CloneableDictionary<int, GaussianWithTime>>).GetGenericTypeDefinition().MakeGenericType(typeof(TData), method.ReturnType, type);
			ConstructorInfo constructor2 = type3.GetConstructor(new Type[5]
			{
				typeof(int),
				typeof(string),
				type,
				typeof(IGaussianShrinkageOps),
				type2
			});
			ConstantExpression constantExpression = Expression.Constant(num);
			ConstantExpression constantExpression2 = Expression.Constant(featureName);
			ConstantExpression constantExpression3 = Expression.Constant(shrinkageOps);
			ConstantExpression constantExpression4 = Expression.Constant(lambdaExpression.Compile());
			Expression<Func<IFeature<TData>>> expression = Expression.Lambda<Func<IFeature<TData>>>(Expression.New(constructor2, constantExpression, constantExpression2, newExpression, constantExpression3, constantExpression4), new ParameterExpression[0]);
			Func<IFeature<TData>> func = expression.Compile();
			IFeature<TData> feature = func();
			array2[i] = feature;
		}
		return array2;
	}

	private IDeltaFeature<TData>[] CompileStaticDeltaFeaturesNoBias<TData>(IEnumerable<string> featuresToCompile, IGaussianShrinkageOps shrinkageOps, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		bool flag = false;
		bool flag2 = false;
		IDeltaFeature<TData>[] array2 = new IDeltaFeature<TData>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string featureName = array[i];
			StaticMethodFeature staticMethodFeature = staticMethodFeatures.Where((StaticMethodFeature def) => def.Name == featureName).FirstOrDefault();
			if (staticMethodFeature == null)
			{
				throw new FeatureNotAvailableException(string.Format(CultureInfo.InvariantCulture, "Feature {0} is not available.", new object[1] { featureName }), featureName);
			}
			MethodInfo method = staticMethodFeature.Method;
			int num = staticMethodFeature.Id;
			if (num < 0)
			{
				if (flag2)
				{
					throw new CompileFeaturesException("You cannot use a mixture of user-defined and automatically generated feature IDs.");
				}
				flag = true;
				num = i + 1;
				if (num >= biasFeatureId && biasFeatureId > 0)
				{
					num++;
				}
			}
			else
			{
				if (flag)
				{
					throw new CompileFeaturesException("You cannot use a mixture of user-defined and automatically generated feature IDs.");
				}
				flag2 = true;
				if (num == biasFeatureId)
				{
					throw new CompileFeaturesException(string.Format(CultureInfo.InvariantCulture, "Feature {0} has the same id as the bias feature (id = {1}).", new object[2] { featureName, num }));
				}
			}
			Type[] array3 = (from param in method.GetParameters()
				select param.ParameterType).ToArray();
			if (array3.Length != 1 || array3[0] != typeof(TData))
			{
				throw new CompileFeaturesException(string.Format(CultureInfo.InvariantCulture, "Input type for feature {0} is not {1}.", new object[2]
				{
					featureName,
					typeof(TData).FullName
				}));
			}
			LargeFeatureAttribute largeFeatureAttribute = (from attr in method.GetCustomAttributes(typeof(LargeFeatureAttribute), inherit: true)
				select (LargeFeatureAttribute)attr).FirstOrDefault();
			Type type;
			NewExpression newExpression;
			if (largeFeatureAttribute != null)
			{
				type = typeof(LargeCloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(method.ReturnType, typeof(GaussianWithTime));
				ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(int) });
				newExpression = Expression.New(constructor, Expression.Constant(largeFeatureAttribute.DictionaryCount));
			}
			else
			{
				type = typeof(CloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(method.ReturnType, typeof(GaussianWithTime));
				newExpression = Expression.New(type);
			}
			Type type2 = typeof(Func<int, int>).GetGenericTypeDefinition().MakeGenericType(typeof(TData), method.ReturnType);
			ParameterExpression parameterExpression = Expression.Parameter(typeof(TData), "x");
			MethodCallExpression body = Expression.Call(method, parameterExpression);
			LambdaExpression lambdaExpression = Expression.Lambda(body, parameterExpression);
			Type type3 = typeof(DictionaryDeltaFeature<int, int, CloneableDictionary<int, GaussianWithTime>>).GetGenericTypeDefinition().MakeGenericType(typeof(TData), method.ReturnType, type);
			ConstructorInfo constructor2 = type3.GetConstructor(new Type[6]
			{
				typeof(int),
				typeof(string),
				type,
				type,
				typeof(IGaussianShrinkageOps),
				type2
			});
			ConstantExpression constantExpression = Expression.Constant(num);
			ConstantExpression constantExpression2 = Expression.Constant(featureName);
			ConstantExpression constantExpression3 = Expression.Constant(shrinkageOps);
			ConstantExpression constantExpression4 = Expression.Constant(lambdaExpression.Compile());
			Expression<Func<IDeltaFeature<TData>>> expression = Expression.Lambda<Func<IDeltaFeature<TData>>>(Expression.New(constructor2, constantExpression, constantExpression2, newExpression, newExpression, constantExpression3, constantExpression4), new ParameterExpression[0]);
			Func<IDeltaFeature<TData>> func = expression.Compile();
			IDeltaFeature<TData> deltaFeature = func();
			array2[i] = deltaFeature;
		}
		return array2;
	}

	private IFeature<TFeatures>[] CompileInstanceFeaturesNoBias(IEnumerable<string> featuresToCompile, IGaussianShrinkageOps shrinkageOps, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		IFeature<TFeatures>[] array2 = new IFeature<TFeatures>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string featureName = array[i];
			MemberInfo memberInfo = instanceFeatures.Where((MemberInfo m) => m.Name == featureName).FirstOrDefault();
			if (memberInfo == null)
			{
				throw new FeatureNotAvailableException(string.Format(CultureInfo.InvariantCulture, "Feature {0} is not available.", new object[1] { featureName }), featureName);
			}
			Type type;
			Type type2;
			LambdaExpression lambdaExpression;
			if (memberInfo.MemberType == MemberTypes.Property)
			{
				PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
				type = typeof(Func<int, int>).GetGenericTypeDefinition().MakeGenericType(typeof(TFeatures), propertyInfo.PropertyType);
				type2 = propertyInfo.PropertyType;
				ParameterExpression parameterExpression = Expression.Parameter(typeof(TFeatures), "x");
				MemberExpression body = Expression.Property(parameterExpression, propertyInfo);
				lambdaExpression = Expression.Lambda(body, parameterExpression);
			}
			else
			{
				if (memberInfo.MemberType != MemberTypes.Field)
				{
					throw new InvalidOperationException();
				}
				FieldInfo fieldInfo = (FieldInfo)memberInfo;
				type = typeof(Func<int, int>).GetGenericTypeDefinition().MakeGenericType(typeof(TFeatures), fieldInfo.FieldType);
				type2 = fieldInfo.FieldType;
				ParameterExpression parameterExpression2 = Expression.Parameter(typeof(TFeatures), "x");
				MemberExpression body2 = Expression.Field(parameterExpression2, fieldInfo);
				lambdaExpression = Expression.Lambda(body2, parameterExpression2);
			}
			int num = i + 1;
			if (num >= biasFeatureId && biasFeatureId > 0)
			{
				num++;
			}
			LargeFeatureAttribute largeFeatureAttribute = (from attr in memberInfo.GetCustomAttributes(typeof(LargeFeatureAttribute), inherit: true)
				select (LargeFeatureAttribute)attr).FirstOrDefault();
			Type type3;
			NewExpression newExpression;
			if (largeFeatureAttribute != null)
			{
				type3 = typeof(LargeCloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(type2, typeof(GaussianWithTime));
				ConstructorInfo constructor = type3.GetConstructor(new Type[1] { typeof(int) });
				newExpression = Expression.New(constructor, Expression.Constant(largeFeatureAttribute.DictionaryCount));
			}
			else
			{
				type3 = typeof(CloneableDictionary<int, int>).GetGenericTypeDefinition().MakeGenericType(type2, typeof(GaussianWithTime));
				newExpression = Expression.New(type3);
			}
			Type type4 = typeof(DictionaryFeature<int, int, CloneableDictionary<int, GaussianWithTime>>).GetGenericTypeDefinition().MakeGenericType(typeof(TFeatures), type2, type3);
			ConstructorInfo constructor2 = type4.GetConstructor(new Type[5]
			{
				typeof(int),
				typeof(string),
				type3,
				typeof(IGaussianShrinkageOps),
				type
			});
			ConstantExpression constantExpression = Expression.Constant(num);
			ConstantExpression constantExpression2 = Expression.Constant(featureName);
			ConstantExpression constantExpression3 = Expression.Constant(shrinkageOps);
			ConstantExpression constantExpression4 = Expression.Constant(lambdaExpression.Compile());
			Expression<Func<IFeature<TFeatures>>> expression = Expression.Lambda<Func<IFeature<TFeatures>>>(Expression.New(constructor2, constantExpression, constantExpression2, newExpression, constantExpression3, constantExpression4), new ParameterExpression[0]);
			Func<IFeature<TFeatures>> func = expression.Compile();
			IFeature<TFeatures> feature = func();
			array2[i] = feature;
		}
		return array2;
	}

	public string[] GetStaticFeatureNames<TData>()
	{
		return (from feature in staticMethodFeatures
			where feature.Method.GetParameters()[0].ParameterType == typeof(TData)
			select feature.Name).ToArray();
	}

	public IFeature<TData>[] CompileStaticFeatures<TData>(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length + 1;
		BiasShrinkageOps shrinkageOps = new BiasShrinkageOps(featureCount, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		IFeature<TData>[] first = new IFeature<TData>[1]
		{
			new BiasFeature<TData>(biasFeatureId, "Bias", featureCount, priorClickProbability, noiseRatio)
		};
		IFeature<TData>[] second = CompileStaticFeaturesNoBias<TData>(array, shrinkageOps, biasFeatureId);
		return first.Concat(second).ToArray();
	}

	public IFeature<TData>[] CompileStaticFeatures<TData>(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		return CompileStaticFeatures<TData>(featuresToCompile, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon, 0);
	}

	public IFeature<TData>[] CompileStaticFeatures<TData>(IEnumerable<string> featuresToCompile, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length;
		GaussianShrinkageOps shrinkageOps = new GaussianShrinkageOps(featureCount, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		return CompileStaticFeaturesNoBias<TData>(array, shrinkageOps, -1);
	}

	public IDeltaFeature<TData>[] CompileStaticDeltaFeatures<TData>(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length + 1;
		BiasShrinkageOps shrinkageOps = new BiasShrinkageOps(featureCount, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		IDeltaFeature<TData>[] first = new IDeltaFeature<TData>[1]
		{
			new BiasDeltaFeature<TData>(biasFeatureId, "Bias", featureCount, priorClickProbability, noiseRatio)
		};
		IDeltaFeature<TData>[] second = CompileStaticDeltaFeaturesNoBias<TData>(array, shrinkageOps, biasFeatureId);
		return first.Concat(second).ToArray();
	}

	public IDeltaFeature<TData>[] CompileStaticDeltaFeatures<TData>(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		return CompileStaticDeltaFeatures<TData>(featuresToCompile, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon, 0);
	}

	public IDeltaFeature<TData>[] CompileStaticDeltaFeatures<TData>(IEnumerable<string> featuresToCompile, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length;
		GaussianShrinkageOps shrinkageOps = new GaussianShrinkageOps(featureCount, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		return CompileStaticDeltaFeaturesNoBias<TData>(array, shrinkageOps, -1);
	}

	public IFeature<TFeatures>[] CompileInstanceFeatures(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon, int biasFeatureId)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length + 1;
		BiasShrinkageOps shrinkageOps = new BiasShrinkageOps(featureCount, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		IFeature<TFeatures>[] first = new IFeature<TFeatures>[1]
		{
			new BiasFeature<TFeatures>(biasFeatureId, "Bias", featureCount, priorClickProbability, noiseRatio)
		};
		IFeature<TFeatures>[] second = CompileInstanceFeaturesNoBias(array, shrinkageOps, biasFeatureId);
		return first.Concat(second).ToArray();
	}

	public IFeature<TFeatures>[] CompileInstanceFeatures(IEnumerable<string> featuresToCompile, double priorClickProbability, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		return CompileInstanceFeatures(featuresToCompile, priorClickProbability, noiseRatio, additionsBetweenShrink, shrinkageEpsilon, 0);
	}

	public IFeature<TFeatures>[] CompileInstanceFeatures(IEnumerable<string> featuresToCompile, double noiseRatio, int additionsBetweenShrink, double shrinkageEpsilon)
	{
		string[] array = featuresToCompile.ToArray();
		int featureCount = array.Length;
		GaussianShrinkageOps shrinkageOps = new GaussianShrinkageOps(featureCount, noiseRatio, additionsBetweenShrink, shrinkageEpsilon);
		return CompileInstanceFeaturesNoBias(array, shrinkageOps, -1);
	}
}
