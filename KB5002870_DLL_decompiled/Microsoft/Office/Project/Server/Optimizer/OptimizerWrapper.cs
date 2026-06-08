using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ATL;

namespace Microsoft.Office.Project.Server.Optimizer;

public class OptimizerWrapper : IDisposable
{
	public enum OptimizerSolutionStatus
	{
		solOptimal = 0,
		solMaxIterationsReached = 1,
		solTimedOut = 2,
		solUnfeasible = 3,
		solNumericalErr = 4,
		solSubOptimal = 5,
		solInternalErr = 6,
		solEngineLoadError = 7,
		solBadInput = 1000
	}

	protected unsafe COptimizerSrv_003CCOptimizerDisolver_003E* OptimizerSrvDisolver;

	protected unsafe EfficientFrontier* EF;

	public unsafe string MPSFilePath
	{
		set
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E obj);
			global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bctor_007D_003Cclass_0020System_003A_003AString_003E(&obj, value);
			global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D(&obj);
		}
	}

	public int SolverOptions
	{
		set
		{
		}
	}

	public unsafe bool WriteModelFile
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
			if (optimizerSrvDisolver != null)
			{
				return *(bool*)((ulong)(nint)optimizerSrvDisolver + 8uL);
			}
			return false;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
		}
	}

	public unsafe OptimizerSolutionStatus SolutionStatus
	{
		get
		{
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
			return (optimizerSrvDisolver != null) ? ((OptimizerSolutionStatus)global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002EGetSolutionStatus(optimizerSrvDisolver)) : OptimizerSolutionStatus.solOptimal;
		}
	}

	public unsafe string ErrorMsg
	{
		get
		{
			//IL_001b: Expected I, but got I8
			uint num = 0u;
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
			CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E* ptr;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E obj);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E obj2);
			if (optimizerSrvDisolver != null)
			{
				ptr = global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj, (CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*)((ulong)(nint)optimizerSrvDisolver + 1144uL));
				try
				{
					num = 1u;
				}
				catch
				{
					//try-fault
					if ((num & 1) != 0)
					{
						num &= 0xFFFFFFFEu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			else
			{
				ptr = global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bctor_007D(&obj2, (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040));
				try
				{
					try
					{
						num = 2u;
					}
					catch
					{
						//try-fault
						if ((num & 2) != 0)
						{
							num &= 0xFFFFFFFDu;
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
						}
						throw;
					}
				}
				catch
				{
					//try-fault
					if ((num & 1) != 0)
					{
						num &= 0xFFFFFFFEu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
					}
					throw;
				}
			}
			string result;
			try
			{
				try
				{
					result = new string(global::_003CModule_003E.ATL_002ECSimpleStringT_003Cwchar_t_002C1_003E_002E_002EPEB_W((CSimpleStringT_003Cwchar_t_002C1_003E*)ptr));
				}
				catch
				{
					//try-fault
					if ((num & 2) != 0)
					{
						num &= 0xFFFFFFFDu;
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj2);
					}
					throw;
				}
				if ((num & 2) != 0)
				{
					num &= 0xFFFFFFFDu;
					global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D(&obj2);
				}
			}
			catch
			{
				//try-fault
				if ((num & 1) != 0)
				{
					num &= 0xFFFFFFFEu;
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E*, void>)(&global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D), &obj);
				}
				throw;
			}
			if ((num & 1) != 0)
			{
				num &= 0xFFFFFFFEu;
				global::_003CModule_003E.ATL_002ECStringT_003Cwchar_t_002CStrTraitMFC_DLL_003Cwchar_t_002CATL_003A_003AChTraitsCRT_003Cwchar_t_003E_0020_003E_0020_003E_002E_007Bdtor_007D(&obj);
			}
			return result;
		}
	}

	public unsafe OptimizerWrapper(int whichSolver)
	{
		//IL_000e: Expected I, but got I8
		//IL_0016: Expected I, but got I8
		//IL_0061: Expected I, but got I8
		//IL_0034: Expected I, but got I8
		EF = null;
		OptimizerSrvDisolver = null;
		if (whichSolver != 0)
		{
			COptimizerSrv_003CCOptimizerDisolver_003E* ptr = (COptimizerSrv_003CCOptimizerDisolver_003E*)global::_003CModule_003E.@new(1176uL);
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver;
			try
			{
				optimizerSrvDisolver = ((ptr == null) ? null : global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002E_007Bctor_007D(ptr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr);
				throw;
			}
			OptimizerSrvDisolver = optimizerSrvDisolver;
		}
		else
		{
			COptimizerSrv_003CCOptimizerDisolver_003E* ptr2 = (COptimizerSrv_003CCOptimizerDisolver_003E*)global::_003CModule_003E.@new(1176uL);
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver2;
			try
			{
				optimizerSrvDisolver2 = ((ptr2 == null) ? null : global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002E_007Bctor_007D(ptr2));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr2);
				throw;
			}
			OptimizerSrvDisolver = optimizerSrvDisolver2;
		}
	}

	private void _007EOptimizerWrapper()
	{
		GC.SuppressFinalize(this);
	}

	public unsafe int CalculateStepWeights(int step, List<double> InWeights, List<double> OutWeights, out double consistencyRatio, out double weightsSum, double[][] __unnamed005)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Matrix_str matrix_str);
		global::_003CModule_003E.Matrix_str_002E_007Bctor_007D(&matrix_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CMatrix cMatrix);
		global::_003CModule_003E.CMatrix_002E_007Bctor_007D(&cMatrix);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str);
		double num = 0.0;
		global::_003CModule_003E.CMatrix_002ECreateMatrix(&cMatrix, __unnamed005.Length, __unnamed005[0].Length, &matrix_str);
		int num2 = 0;
		if (0 < (nint)__unnamed005.LongLength)
		{
			long num3 = 0L;
			do
			{
				int num4 = 0;
				double[] array = __unnamed005[num2];
				if (0 < (nint)array.LongLength)
				{
					long num5 = 0L;
					do
					{
						*(double*)(*(long*)(num3 + *(long*)(&matrix_str)) + num5) = array[num4];
						num4++;
						num5 += 8;
						array = __unnamed005[num2];
					}
					while (num4 < (nint)array.LongLength);
				}
				num2++;
				num3 += 8;
			}
			while (num2 < (nint)__unnamed005.LongLength);
		}
		COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver;
		if (step == 1)
		{
			optimizerSrvDisolver = OptimizerSrvDisolver;
			if (optimizerSrvDisolver == null || !global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcImportanceVectorStep1(optimizerSrvDisolver, &matrix_str, &vector_str, &num))
			{
				global::_003CModule_003E.CMatrix_002EDestroyMatrix(&cMatrix, &matrix_str);
				return -1;
			}
			consistencyRatio = num;
		}
		else
		{
			global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, InWeights.Count, &vector_str);
			int num6 = 0;
			if (0 < InWeights.Count)
			{
				long num7 = 0L;
				do
				{
					*(double*)(num7 + *(long*)(&vector_str)) = InWeights[num6];
					num6++;
					num7 += 8;
				}
				while (num6 < InWeights.Count);
			}
			optimizerSrvDisolver = OptimizerSrvDisolver;
			if (optimizerSrvDisolver == null || !global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcImportanceVector(optimizerSrvDisolver, &matrix_str, &vector_str))
			{
				global::_003CModule_003E.CMatrix_002EDestroyMatrix(&cMatrix, &matrix_str);
				return -1;
			}
		}
		global::_003CModule_003E.CMatrix_002EDestroyMatrix(&cMatrix, &matrix_str);
		optimizerSrvDisolver = OptimizerSrvDisolver;
		double num8 = ((optimizerSrvDisolver == null) ? 0.0 : global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002EGetWeightsSum(optimizerSrvDisolver));
		weightsSum = num8;
		OutWeights.Capacity = System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8));
		int num9 = 0;
		if (0 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8)))
		{
			long num10 = 0L;
			do
			{
				OutWeights.Add(*(double*)(num10 + *(long*)(&vector_str)));
				num9++;
				num10 += 8;
			}
			while (num9 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8)));
		}
		return 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool CalculateSolution(List<WeightStruct> weights, List<ConstraintStruct> constraints, int constraintSize, int solutionType, [MarshalAs(UnmanagedType.U1)] bool bUseForceConstraintsFlag, List<Dependencies> Dependencies, List<bool> decisionVars, List<int> useCoefs, out double objValue)
	{
		//IL_00b4: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		//IL_0147: Expected I, but got I8
		//IL_0184: Expected I, but got I8
		//IL_01dc: Expected I, but got I8
		//IL_0299: Expected I, but got I8
		//IL_02c4: Expected I, but got I8
		//IL_02e8: Expected I, but got I8
		//IL_03ff: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CMatrix cMatrix);
		global::_003CModule_003E.CMatrix_002E_007Bctor_007D(&cMatrix);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CArray_003Cint_002Cint_003E cArray_003Cint_002Cint_003E);
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bctor_007D(&cArray_003Cint_002Cint_003E);
		bool result;
		try
		{
			double num = 0.0;
			global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, weights.Count, &vector_str);
			ulong num2 = (ulong)constraints.Count;
			ulong num3 = ((num2 > 256204778801521550L) ? ulong.MaxValue : (num2 * 72));
			Constraints_List_Member* ptr = (Constraints_List_Member*)global::_003CModule_003E.new_005B_005D((num3 > 18446744073709551607uL) ? ulong.MaxValue : (num3 + 8));
			Constraints_List_Member* ptr3;
			try
			{
				if (ptr != null)
				{
					*(ulong*)ptr = num2;
					Constraints_List_Member* ptr2 = (Constraints_List_Member*)((ulong)(nint)ptr + 8uL);
					global::_003CModule_003E.__ehvec_ctor(ptr2, 72uL, num2, (delegate*<void*, void>)(delegate*<Constraints_List_Member*, Constraints_List_Member*>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bctor_007D), (delegate*<void*, void>)(delegate*<Constraints_List_Member*, void>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bdtor_007D));
					ptr3 = ptr2;
				}
				else
				{
					ptr3 = null;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete_005B_005D(ptr);
				throw;
			}
			global::_003CModule_003E.CArray_003Cint_002Cint_003E_002ESetSize(&cArray_003Cint_002Cint_003E, 0L, 25L);
			int num4 = 0;
			if (0 < weights.Count)
			{
				long num5 = 0L;
				do
				{
					WeightStruct weightStruct = weights[num4];
					*(double*)(num5 + *(long*)(&vector_str)) = weightStruct.weight;
					if (null == useCoefs)
					{
						global::_003CModule_003E.CArray_003Cint_002Cint_003E_002EAdd(&cArray_003Cint_002Cint_003E, weightStruct.FIO);
					}
					else
					{
						global::_003CModule_003E.CArray_003Cint_002Cint_003E_002EAdd(&cArray_003Cint_002Cint_003E, useCoefs[num4]);
					}
					num4++;
					num5 += 8;
				}
				while (num4 < weights.Count);
			}
			int num6 = 0;
			if (0 < constraints.Count)
			{
				Constraints_List_Member* ptr4 = (Constraints_List_Member*)((ulong)(nint)ptr3 + 56uL);
				do
				{
					ConstraintStruct constraintStruct = constraints[num6];
					*(double*)((ulong)(nint)ptr4 - 8uL) = constraintStruct.min_limit;
					*(double*)ptr4 = constraintStruct.max_limit;
					*(int*)((ulong)(nint)ptr4 + 8uL) = constraintStruct.points;
					Constraints_List_Member* ptr5 = (Constraints_List_Member*)((nint)ptr3 + (long)num6 * 72L + 8);
					global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002ESetSize((CArray_003Cdouble_002Cdouble_003E*)ptr5, 0L, 25L);
					int num7 = 0;
					if (0 < constraintStruct.constraints_values.Count)
					{
						do
						{
							global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002EAdd((CArray_003Cdouble_002Cdouble_003E*)ptr5, constraintStruct.constraints_values[num7]);
							num7++;
						}
						while (num7 < constraintStruct.constraints_values.Count);
					}
					num6++;
					ptr4 = (Constraints_List_Member*)((ulong)(nint)ptr4 + 72uL);
				}
				while (num6 < constraints.Count);
			}
			ulong num8 = (ulong)weights.Count;
			int* ptr6 = (int*)global::_003CModule_003E.new_005B_005D((num8 > 4611686018427387903L) ? ulong.MaxValue : (num8 * 4));
			int num9 = 0;
			int num10 = -1;
			int num11 = 0;
			if (0 < Dependencies.Count)
			{
				do
				{
					num9 = (int)(num9 + ((nint)Dependencies[num11].Indexes.LongLength + 2));
					num11++;
				}
				while (num11 < Dependencies.Count);
			}
			num9++;
			ulong num12 = (ulong)num9;
			int* ptr7 = (int*)global::_003CModule_003E.new_005B_005D((num12 > 4611686018427387903L) ? ulong.MaxValue : (num12 * 4));
			int num15;
			if (ptr7 != null)
			{
				int num13 = 0;
				if (0 < Dependencies.Count)
				{
					do
					{
						num10++;
						int* ptr8 = (int*)((long)num10 * 4L + (nint)ptr7);
						*ptr8 = (int)Dependencies[num13].Type;
						int num14 = 0;
						if (0 < (nint)Dependencies[num13].Indexes.LongLength)
						{
							int* ptr9 = (int*)((ulong)(nint)ptr8 + 4uL);
							do
							{
								int[] indexes = Dependencies[num13].Indexes;
								*ptr9 = indexes[num14];
								num14++;
								ptr9 = (int*)((ulong)(nint)ptr9 + 4uL);
							}
							while (num14 < (nint)Dependencies[num13].Indexes.LongLength);
						}
						*(int*)((long)((nint)Dependencies[num13].Indexes.LongLength + num10 + 1) * 4L + (nint)ptr7) = -1;
						num10 = (int)(num10 + ((nint)Dependencies[num13].Indexes.LongLength + 1));
						num13++;
					}
					while (num13 < Dependencies.Count);
				}
				*(int*)((long)(num10 + 1) * 4L + (nint)ptr7) = -1;
				COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
				if (optimizerSrvDisolver == null || !global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcSolution(optimizerSrvDisolver, &vector_str, ptr3, constraintSize, &cArray_003Cint_002Cint_003E, ptr6, &num, solutionType, bUseForceConstraintsFlag, ptr7, num9))
				{
					optimizerSrvDisolver = OptimizerSrvDisolver;
					if (((optimizerSrvDisolver != null) ? global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002EGetSolutionStatus(optimizerSrvDisolver) : 0) != 3)
					{
						num15 = 0;
						goto IL_0393;
					}
				}
				num15 = 1;
				goto IL_0393;
			}
			goto IL_03b6;
			IL_0393:
			bool flag = (byte)num15 != 0;
			global::_003CModule_003E.delete_005B_005D(ptr7);
			if (ptr3 != null)
			{
				global::_003CModule_003E.Constraints_List_Member_002E__vecDelDtor(ptr3, 3u);
			}
			if (!flag)
			{
				global::_003CModule_003E.delete_005B_005D(ptr6);
				goto IL_03b6;
			}
			objValue = num;
			decisionVars.Capacity = weights.Count;
			int num16 = 0;
			if (0 < weights.Count)
			{
				int* ptr10 = ptr6;
				do
				{
					byte item = (byte)((*ptr10 != 0) ? 1 : 0);
					decisionVars.Add(item != 0);
					num16++;
					ptr10 = (int*)((ulong)(nint)ptr10 + 4uL);
				}
				while (num16 < weights.Count);
			}
			global::_003CModule_003E.delete_005B_005D(ptr6);
			result = flag;
			goto end_IL_0018;
			IL_03b6:
			result = false;
			end_IL_0018:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArray_003Cint_002Cint_003E*, void>)(&global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D), &cArray_003Cint_002Cint_003E);
			throw;
		}
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D(&cArray_003Cint_002Cint_003E);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool CalculateEfficientFrontier(List<WeightStruct> weights, List<ConstraintStruct> constraints, int solutionType, [MarshalAs(UnmanagedType.U1)] bool bUseForceConstraintsFlag, Dependencies[] Dependencies, List<List<int>> decisionVars, List<double> limitVector, List<double> objFuncValues, List<double> usedLimitVector)
	{
		//IL_00a7: Expected I, but got I8
		//IL_0087: Expected I, but got I8
		//IL_0121: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		//IL_01df: Expected I, but got I8
		//IL_01b5: Expected I, but got I8
		//IL_0277: Expected I, but got I8
		//IL_029e: Expected I, but got I8
		//IL_02b3: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CMatrix cMatrix);
		global::_003CModule_003E.CMatrix_002E_007Bctor_007D(&cMatrix);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CArray_003Cint_002Cint_003E cArray_003Cint_002Cint_003E);
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bctor_007D(&cArray_003Cint_002Cint_003E);
		bool result;
		try
		{
			global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, weights.Count, &vector_str);
			ulong num = (ulong)constraints.Count;
			ulong num2 = ((num > 256204778801521550L) ? ulong.MaxValue : (num * 72));
			Constraints_List_Member* ptr = (Constraints_List_Member*)global::_003CModule_003E.new_005B_005D((num2 > 18446744073709551607uL) ? ulong.MaxValue : (num2 + 8));
			Constraints_List_Member* ptr3;
			try
			{
				if (ptr != null)
				{
					*(ulong*)ptr = num;
					Constraints_List_Member* ptr2 = (Constraints_List_Member*)((ulong)(nint)ptr + 8uL);
					global::_003CModule_003E.__ehvec_ctor(ptr2, 72uL, num, (delegate*<void*, void>)(delegate*<Constraints_List_Member*, Constraints_List_Member*>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bctor_007D), (delegate*<void*, void>)(delegate*<Constraints_List_Member*, void>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bdtor_007D));
					ptr3 = ptr2;
				}
				else
				{
					ptr3 = null;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete_005B_005D(ptr);
				throw;
			}
			global::_003CModule_003E.CArray_003Cint_002Cint_003E_002ESetSize(&cArray_003Cint_002Cint_003E, 0L, 25L);
			int num3 = 0;
			if (0 < weights.Count)
			{
				long num4 = 0L;
				do
				{
					WeightStruct weightStruct = weights[num3];
					*(double*)(num4 + *(long*)(&vector_str)) = weightStruct.weight;
					global::_003CModule_003E.CArray_003Cint_002Cint_003E_002EAdd(&cArray_003Cint_002Cint_003E, weightStruct.FIO);
					num3++;
					num4 += 8;
				}
				while (num3 < weights.Count);
			}
			int num5 = 0;
			if (0 < constraints.Count)
			{
				Constraints_List_Member* ptr4 = (Constraints_List_Member*)((ulong)(nint)ptr3 + 56uL);
				do
				{
					ConstraintStruct constraintStruct = constraints[num5];
					*(double*)((ulong)(nint)ptr4 - 8uL) = constraintStruct.min_limit;
					*(double*)ptr4 = constraintStruct.max_limit;
					*(int*)((ulong)(nint)ptr4 + 8uL) = constraintStruct.points;
					Constraints_List_Member* ptr5 = (Constraints_List_Member*)((nint)ptr3 + (long)num5 * 72L + 8);
					global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002ESetSize((CArray_003Cdouble_002Cdouble_003E*)ptr5, 0L, 25L);
					int num6 = 0;
					if (0 < constraintStruct.constraints_values.Count)
					{
						do
						{
							global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002EAdd((CArray_003Cdouble_002Cdouble_003E*)ptr5, constraintStruct.constraints_values[num6]);
							num6++;
						}
						while (num6 < constraintStruct.constraints_values.Count);
					}
					num5++;
					ptr4 = (Constraints_List_Member*)((ulong)(nint)ptr4 + 72uL);
				}
				while (num5 < constraints.Count);
			}
			EfficientFrontier* ptr6 = (EfficientFrontier*)global::_003CModule_003E.@new(56uL);
			EfficientFrontier* ptr7;
			try
			{
				ptr7 = ((ptr6 == null) ? null : global::_003CModule_003E.EfficientFrontier_002E_007Bctor_007D(ptr6));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete(ptr6);
				throw;
			}
			EF = ptr7;
			if (!global::_003CModule_003E.EfficientFrontier_002EInit(ptr7, ptr3, solutionType))
			{
				goto IL_034a;
			}
			int num7 = 0;
			int num8 = -1;
			int num9 = 0;
			int num10 = Dependencies.Length;
			if (0 < num10)
			{
				do
				{
					num7 = (int)(num7 + ((nint)Dependencies[num9].Indexes.LongLength + 2));
					num9++;
				}
				while (num9 < num10);
			}
			num7++;
			ulong num11 = (ulong)num7;
			int* ptr8 = (int*)global::_003CModule_003E.new_005B_005D((num11 > 4611686018427387903L) ? ulong.MaxValue : (num11 * 4));
			int num12 = 0;
			if (0 < (nint)Dependencies.LongLength)
			{
				do
				{
					num8++;
					int* ptr9 = (int*)((long)num8 * 4L + (nint)ptr8);
					*ptr9 = (int)Dependencies[num12].Type;
					int num13 = 0;
					int[] indexes = Dependencies[num12].Indexes;
					if (0 < (nint)indexes.LongLength)
					{
						int* ptr10 = (int*)((ulong)(nint)ptr9 + 4uL);
						do
						{
							*ptr10 = indexes[num13];
							num13++;
							ptr10 = (int*)((ulong)(nint)ptr10 + 4uL);
							indexes = Dependencies[num12].Indexes;
						}
						while (num13 < (nint)indexes.LongLength);
					}
					*(int*)((long)((nint)Dependencies[num12].Indexes.LongLength + num8 + 1) * 4L + (nint)ptr8) = -1;
					num8 = (int)(num8 + ((nint)Dependencies[num12].Indexes.LongLength + 1));
					num12++;
				}
				while (num12 < (nint)Dependencies.LongLength);
			}
			*(int*)((long)(num8 + 1) * 4L + (nint)ptr8) = -1;
			COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
			bool flag = optimizerSrvDisolver != null && global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcEfficientFrontier(optimizerSrvDisolver, &vector_str, ptr3, 1, &cArray_003Cint_002Cint_003E, EF, bUseForceConstraintsFlag, ptr8, num7);
			global::_003CModule_003E.CMatrix_002EDestroyVector(&cMatrix, &vector_str);
			if (!flag || !global::_003CModule_003E.EfficientFrontier_002ECalcUsedLimitVector(EF))
			{
				goto IL_034a;
			}
			decisionVars.Capacity = *(int*)((ulong)(nint)EF + 8uL);
			int num14 = 0;
			if (0 < *(int*)((ulong)(nint)EF + 8uL))
			{
				long num15 = 0L;
				do
				{
					List<int> list = new List<int>();
					list.Capacity = weights.Count;
					int num16 = 0;
					if (0 < weights.Count)
					{
						long num17 = 0L;
						do
						{
							list.Add(*(int*)(*(long*)(*(long*)((ulong)(nint)EF + 16uL) + num15) + num17));
							num16++;
							num17 += 4;
						}
						while (num16 < weights.Count);
					}
					decisionVars.Add(list);
					limitVector.Add(*(double*)(*(long*)((ulong)(nint)EF + 32uL) + num15));
					objFuncValues.Add(*(double*)(*(long*)((ulong)(nint)EF + 40uL) + num15));
					usedLimitVector.Add(*(double*)(*(long*)((ulong)(nint)EF + 48uL) + num15));
					num14++;
					num15 += 8;
				}
				while (num14 < *(int*)((ulong)(nint)EF + 8uL));
			}
			if (ptr3 != null)
			{
				global::_003CModule_003E.Constraints_List_Member_002E__vecDelDtor(ptr3, 3u);
			}
			result = true;
			goto end_IL_0018;
			IL_034a:
			result = false;
			end_IL_0018:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArray_003Cint_002Cint_003E*, void>)(&global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D), &cArray_003Cint_002Cint_003E);
			throw;
		}
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D(&cArray_003Cint_002Cint_003E);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool CalcMinHCLimit(ValueType Val, List<int> ForceInOut, List<bool> DecVars, List<WeightStruct> Weights, List<ConstraintStruct> Constraints)
	{
		//IL_00f7: Expected I, but got I8
		//IL_00d5: Expected I, but got I8
		//IL_0174: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01fa: Expected I, but got I8
		//IL_0435: Expected I, but got I8
		double num = 0.0;
		double num2 = (double)Val * 0.01;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CMatrix cMatrix);
		global::_003CModule_003E.CMatrix_002E_007Bctor_007D(&cMatrix);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CArray_003Cint_002Cint_003E cArray_003Cint_002Cint_003E);
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bctor_007D(&cArray_003Cint_002Cint_003E);
		bool result;
		try
		{
			ulong num3 = (ulong)Weights.Count;
			int* ptr = (int*)global::_003CModule_003E.new_005B_005D((num3 > 4611686018427387903L) ? ulong.MaxValue : (num3 * 4));
			global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, Weights.Count, &vector_str);
			ulong num4 = (ulong)Constraints.Count;
			ulong num5 = ((num4 > 256204778801521550L) ? ulong.MaxValue : (num4 * 72));
			Constraints_List_Member* ptr2 = (Constraints_List_Member*)global::_003CModule_003E.new_005B_005D((num5 > 18446744073709551607uL) ? ulong.MaxValue : (num5 + 8));
			Constraints_List_Member* ptr4;
			try
			{
				if (ptr2 != null)
				{
					*(ulong*)ptr2 = num4;
					Constraints_List_Member* ptr3 = (Constraints_List_Member*)((ulong)(nint)ptr2 + 8uL);
					global::_003CModule_003E.__ehvec_ctor(ptr3, 72uL, num4, (delegate*<void*, void>)(delegate*<Constraints_List_Member*, Constraints_List_Member*>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bctor_007D), (delegate*<void*, void>)(delegate*<Constraints_List_Member*, void>)(&global::_003CModule_003E.Constraints_List_Member_002E_007Bdtor_007D));
					ptr4 = ptr3;
				}
				else
				{
					ptr4 = null;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.delete_005B_005D(ptr2);
				throw;
			}
			global::_003CModule_003E.CArray_003Cint_002Cint_003E_002ESetSize(&cArray_003Cint_002Cint_003E, 0L, 25L);
			int num6 = 0;
			if (0 < Weights.Count)
			{
				long num7 = 0L;
				do
				{
					WeightStruct weightStruct = Weights[num6];
					*(double*)(num7 + *(long*)(&vector_str)) = weightStruct.weight;
					global::_003CModule_003E.CArray_003Cint_002Cint_003E_002EAdd(&cArray_003Cint_002Cint_003E, weightStruct.FIO);
					num6++;
					num7 += 8;
				}
				while (num6 < Weights.Count);
			}
			int num8 = 0;
			if (0 < Constraints.Count)
			{
				Constraints_List_Member* ptr5 = (Constraints_List_Member*)((ulong)(nint)ptr4 + 56uL);
				do
				{
					ConstraintStruct constraintStruct = Constraints[num8];
					*(double*)((ulong)(nint)ptr5 - 8uL) = constraintStruct.min_limit;
					*(double*)ptr5 = constraintStruct.max_limit;
					*(int*)((ulong)(nint)ptr5 + 8uL) = constraintStruct.points;
					Constraints_List_Member* ptr6 = (Constraints_List_Member*)((nint)ptr4 + (long)num8 * 72L + 8);
					global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002ESetSize((CArray_003Cdouble_002Cdouble_003E*)ptr6, 0L, 25L);
					int num9 = 0;
					if (0 < constraintStruct.constraints_values.Count)
					{
						do
						{
							global::_003CModule_003E.CArray_003Cdouble_002Cdouble_003E_002EAdd((CArray_003Cdouble_002Cdouble_003E*)ptr6, constraintStruct.constraints_values[num9]);
							num9++;
						}
						while (num9 < constraintStruct.constraints_values.Count);
					}
					num8++;
					ptr5 = (Constraints_List_Member*)((ulong)(nint)ptr5 + 72uL);
				}
				while (num8 < Constraints.Count);
			}
			EfficientFrontier* eF = EF;
			long num10 = *(long*)((ulong)(nint)eF + 40uL);
			double num11 = *(double*)num10;
			bool flag;
			if (num11 == (double)Val)
			{
				(double)Val = *(double*)(*(ulong*)((ulong)(nint)eF + 32uL));
			}
			else
			{
				if (!(num11 > 0.0) || !(num11 > (double)Val))
				{
					num8 = 1;
					int num12 = *(int*)((ulong)(nint)eF + 8uL);
					if (1 < num12)
					{
						long num13 = 1L;
						long num14 = num10 + 8;
						while (true)
						{
							double num15 = *(double*)num14;
							if (!(Math.Abs(num15 - (double)Val) <= num2))
							{
								if (!(num15 > (double)Val))
								{
									num8++;
									num13++;
									num14 += 8;
									if (num8 >= num12)
									{
										break;
									}
									continue;
								}
								long num16 = (long)(num8 - 1) * 8L;
								long num17 = *(long*)((ulong)(nint)eF + 32uL);
								double num18 = *(double*)(num16 + num17);
								double num19 = *(double*)(num16 + num10);
								long num20 = (long)num8 * 8L;
								double num21 = *(double*)(num20 + num17);
								double num22 = *(double*)(num20 + num10);
								if (num18 == 0.0 && num21 == 0.0 && num19 == 0.0 && num22 == 0.0)
								{
									break;
								}
								int num23 = -1;
								COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
								if (optimizerSrvDisolver == null || !global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcConstraintLimitForObjFValue(optimizerSrvDisolver, &vector_str, ptr4, &cArray_003Cint_002Cint_003E, -1, false, &num23, 1, ptr, num18, num19, num21, num22, (double)Val, &num))
								{
									goto IL_03e6;
								}
								DecVars.Capacity = Weights.Count;
								int num24 = 0;
								if (0 < Weights.Count)
								{
									int* ptr7 = ptr;
									do
									{
										byte item = (byte)((*ptr7 != 0) ? 1 : 0);
										DecVars.Add(item != 0);
										num24++;
										ptr7 = (int*)((ulong)(nint)ptr7 + 4uL);
									}
									while (num24 < Weights.Count);
								}
								global::_003CModule_003E.delete_005B_005D(ptr);
								(double)Val = num;
							}
							else
							{
								(double)Val = *(double*)((long)num8 * 8L + *(long*)((ulong)(nint)eF + 32uL));
								int num25 = 0;
								if (0 < ForceInOut.Count)
								{
									long num26 = num13 * 8;
									long num27 = 0L;
									do
									{
										byte item2 = (byte)((*(int*)(*(long*)(*(long*)((ulong)(nint)EF + 16uL) + num26) + num27) != 0) ? 1 : 0);
										DecVars.Add(item2 != 0);
										num25++;
										num27 += 4;
									}
									while (num25 < ForceInOut.Count);
								}
							}
							result = true;
							goto end_IL_0036;
						}
					}
					flag = false;
					goto IL_03a1;
				}
				(double)Val = 0.0;
			}
			flag = true;
			goto IL_03a1;
			IL_03e6:
			global::_003CModule_003E.delete_005B_005D(ptr);
			bool flag2 = false;
			goto IL_03f0;
			IL_03a1:
			flag2 = flag;
			goto IL_03f0;
			IL_03f0:
			result = flag2;
			end_IL_0036:;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CArray_003Cint_002Cint_003E*, void>)(&global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D), &cArray_003Cint_002Cint_003E);
			throw;
		}
		global::_003CModule_003E.CArray_003Cint_002Cint_003E_002E_007Bdtor_007D(&cArray_003Cint_002Cint_003E);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool CalculateDriversCosts(double[] projectCosts, int maxStep, int destStep, List<double> driversCost, double[][][] ImportanceMatrix)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out CMatrix cMatrix);
		global::_003CModule_003E.CMatrix_002E_007Bctor_007D(&cMatrix);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Matrix_str matrix_str);
		global::_003CModule_003E.Matrix_str_002E_007Bctor_007D(&matrix_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Vector_str vector_str2);
		global::_003CModule_003E.Vector_str_002E_007Bctor_007D(&vector_str2);
		bool flag = false;
		if (maxStep > 1)
		{
			int num = maxStep - 2;
			int num8;
			do
			{
				double[][] array = ImportanceMatrix[num];
				global::_003CModule_003E.CMatrix_002ECreateMatrix(&cMatrix, array.Length, array[0].Length, &matrix_str);
				int num2 = 0;
				double[][] array2 = ImportanceMatrix[num];
				if (0 < (nint)array2.LongLength)
				{
					long num3 = 0L;
					do
					{
						int num4 = 0;
						double[] array3 = array2[num2];
						if (0 < (nint)array3.LongLength)
						{
							long num5 = 0L;
							do
							{
								*(double*)(*(long*)(num3 + *(long*)(&matrix_str)) + num5) = array3[num4];
								num4++;
								num5 += 8;
								array3 = ImportanceMatrix[num][num2];
							}
							while (num4 < (nint)array3.LongLength);
						}
						num2++;
						num3 += 8;
						array2 = ImportanceMatrix[num];
					}
					while (num2 < (nint)array2.LongLength);
				}
				if (System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str2, 8)) == 0)
				{
					global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, System.Runtime.CompilerServices.Unsafe.As<Matrix_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref matrix_str, 8)), &vector_str2);
					if (System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str2, 8)) > (nint)projectCosts.LongLength)
					{
						throw new Exception("Projects costs and importance matrix size mismatch!");
					}
					int num6 = 0;
					if (0 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str2, 8)))
					{
						long num7 = 0L;
						do
						{
							*(double*)(num7 + *(long*)(&vector_str2)) = projectCosts[num6];
							num6++;
							num7 += 8;
						}
						while (num6 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str2, 8)));
					}
				}
				else
				{
					global::_003CModule_003E.CMatrix_002ECopyVector(&cMatrix, &vector_str, &vector_str2);
				}
				if (System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8)) > 0)
				{
					global::_003CModule_003E.CMatrix_002EDestroyVector(&cMatrix, &vector_str);
				}
				global::_003CModule_003E.CMatrix_002ECreateVector(&cMatrix, System.Runtime.CompilerServices.Unsafe.As<Matrix_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref matrix_str, 12)), &vector_str);
				COptimizerSrv_003CCOptimizerDisolver_003E* optimizerSrvDisolver = OptimizerSrvDisolver;
				if (optimizerSrvDisolver != null && global::_003CModule_003E.COptimizerSrv_003CCOptimizerDisolver_003E_002ECalcMoneySpentOnDrivers(optimizerSrvDisolver, &matrix_str, &vector_str2, &vector_str, &flag))
				{
					num += -1;
					num8 = num + 2;
					continue;
				}
				throw new Exception(ErrorMsg);
			}
			while (num8 != destStep && num8 > 1);
		}
		int num9 = 0;
		if (0 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8)))
		{
			long num10 = 0L;
			do
			{
				driversCost.Add(*(double*)(num10 + *(long*)(&vector_str)));
				num9++;
				num10 += 8;
			}
			while (num9 < System.Runtime.CompilerServices.Unsafe.As<Vector_str, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref vector_str, 8)));
		}
		return !flag;
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			GC.SuppressFinalize(this);
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
