using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal sealed class WinProjProjectData : IWinProjProjectData
{
	internal delegate bool NMinus1Checker(IProjectServerSqlSessionProvider provider);

	internal struct PIDDataRow
	{
		private int _pid;

		private System.Version _minimumVersion;

		private NMinus1Checker _nMinus1Checker;

		internal int Pid => _pid;

		internal PIDDataRow(int pid, System.Version minimumVersion, NMinus1Checker dbClassId)
		{
			_pid = pid;
			_minimumVersion = minimumVersion;
			_nMinus1Checker = dbClassId;
		}

		internal bool DoesMatch(System.Version version, IProjectServerSqlSessionProvider provider)
		{
			if (version >= _minimumVersion)
			{
				if (_nMinus1Checker == null)
				{
					return true;
				}
				if (provider == null)
				{
					return false;
				}
				if (_nMinus1Checker(provider))
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	private static readonly int[] EmptyArrayOfPids = new int[0];

	private System.Version _version;

	private static System.Version Version12 = new System.Version(12, 0);

	private static System.Version Version14 = new System.Version(14, 0);

	private static System.Version Version15 = new System.Version(15, 0);

	private static System.Version Version16Tap1 = new System.Version(16, 0, 3030);

	private static System.Version Version16Tap2 = new System.Version(16, 0, 4008);

	private static System.Version Version16Tap3 = new System.Version(16, 0, 4014);

	private static NMinus1Checker NoMinus1Checker = null;

	private static PIDDataRow[] CalendarBoolDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(222298112, Version12, NoMinus1Checker),
		new PIDDataRow(222298137, Version12, NoMinus1Checker),
		new PIDDataRow(222298146, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ProjectBoolDataRows = new PIDDataRow[22]
	{
		new PIDDataRow(37748761, Version12, NoMinus1Checker),
		new PIDDataRow(37748762, Version12, NoMinus1Checker),
		new PIDDataRow(37748786, Version12, NoMinus1Checker),
		new PIDDataRow(37748793, Version12, NoMinus1Checker),
		new PIDDataRow(37748794, Version12, NoMinus1Checker),
		new PIDDataRow(37748802, Version12, NoMinus1Checker),
		new PIDDataRow(37748803, Version12, NoMinus1Checker),
		new PIDDataRow(37748804, Version12, NoMinus1Checker),
		new PIDDataRow(37753737, Version12, NoMinus1Checker),
		new PIDDataRow(37753738, Version12, NoMinus1Checker),
		new PIDDataRow(37753741, Version12, NoMinus1Checker),
		new PIDDataRow(37748801, Version12, NoMinus1Checker),
		new PIDDataRow(37748740, Version12, NoMinus1Checker),
		new PIDDataRow(37753780, Version12, NoMinus1Checker),
		new PIDDataRow(37753760, Version12, NoMinus1Checker),
		new PIDDataRow(37753761, Version12, NoMinus1Checker),
		new PIDDataRow(37753762, Version12, NoMinus1Checker),
		new PIDDataRow(37753763, Version12, NoMinus1Checker),
		new PIDDataRow(37753793, Version12, NoMinus1Checker),
		new PIDDataRow(37753783, Version12, NoMinus1Checker),
		new PIDDataRow(37748759, Version12, NoMinus1Checker),
		new PIDDataRow(37753800, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] AssignmentBoolDataRows = new PIDDataRow[13]
	{
		new PIDDataRow(255852679, Version12, NoMinus1Checker),
		new PIDDataRow(255852614, Version12, NoMinus1Checker),
		new PIDDataRow(255852676, Version12, NoMinus1Checker),
		new PIDDataRow(255852616, Version12, NoMinus1Checker),
		new PIDDataRow(255852619, Version12, NoMinus1Checker),
		new PIDDataRow(255852617, Version12, NoMinus1Checker),
		new PIDDataRow(255852618, Version12, NoMinus1Checker),
		new PIDDataRow(255852817, Version12, NoMinus1Checker),
		new PIDDataRow(255852800, Version12, NoMinus1Checker),
		new PIDDataRow(255853188, Version12, NoMinus1Checker),
		new PIDDataRow(255853187, Version12, NoMinus1Checker),
		new PIDDataRow(255853208, Version12, NoMinus1Checker),
		new PIDDataRow(255852821, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] EntAssignmentBoolDataRows = new PIDDataRow[8]
	{
		new PIDDataRow(255852679, Version12, NoMinus1Checker),
		new PIDDataRow(255852614, Version12, NoMinus1Checker),
		new PIDDataRow(255852676, Version12, NoMinus1Checker),
		new PIDDataRow(255852616, Version12, NoMinus1Checker),
		new PIDDataRow(255852619, Version12, NoMinus1Checker),
		new PIDDataRow(255852617, Version12, NoMinus1Checker),
		new PIDDataRow(255852618, Version12, NoMinus1Checker),
		new PIDDataRow(255852817, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ResourceBoolDataRows = new PIDDataRow[15]
	{
		new PIDDataRow(205520921, Version12, NoMinus1Checker),
		new PIDDataRow(205520977, Version12, NoMinus1Checker),
		new PIDDataRow(205520980, Version12, NoMinus1Checker),
		new PIDDataRow(205521059, Version12, NoMinus1Checker),
		new PIDDataRow(205520930, Version12, NoMinus1Checker),
		new PIDDataRow(205521194, Version12, NoMinus1Checker),
		new PIDDataRow(205521582, Version12, NoMinus1Checker),
		new PIDDataRow(205521631, Version12, NoMinus1Checker),
		new PIDDataRow(205521587, Version12, NoMinus1Checker),
		new PIDDataRow(205521632, Version12, NoMinus1Checker),
		new PIDDataRow(205521592, Version12, NoMinus1Checker),
		new PIDDataRow(205521200, Version12, NoMinus1Checker),
		new PIDDataRow(205521648, Version12, NoMinus1Checker),
		new PIDDataRow(205521696, Version12, NoMinus1Checker),
		new PIDDataRow(205521737, Version16Tap3, NoMinus1Checker)
	};

	private static PIDDataRow[] EntResourceBoolDataRows = new PIDDataRow[13]
	{
		new PIDDataRow(205520921, Version12, NoMinus1Checker),
		new PIDDataRow(205520977, Version12, NoMinus1Checker),
		new PIDDataRow(205520980, Version12, NoMinus1Checker),
		new PIDDataRow(205521059, Version12, NoMinus1Checker),
		new PIDDataRow(205520930, Version12, NoMinus1Checker),
		new PIDDataRow(205521194, Version12, NoMinus1Checker),
		new PIDDataRow(205521582, Version12, NoMinus1Checker),
		new PIDDataRow(205521631, Version12, NoMinus1Checker),
		new PIDDataRow(205521587, Version12, NoMinus1Checker),
		new PIDDataRow(205521592, Version12, NoMinus1Checker),
		new PIDDataRow(205521648, Version12, NoMinus1Checker),
		new PIDDataRow(205521696, Version12, NoMinus1Checker),
		new PIDDataRow(205521737, Version16Tap1, NoMinus1Checker)
	};

	private static PIDDataRow[] TaskBoolDataRows = new PIDDataRow[29]
	{
		new PIDDataRow(188743905, Version12, NoMinus1Checker),
		new PIDDataRow(188743704, Version12, NoMinus1Checker),
		new PIDDataRow(188743699, Version12, NoMinus1Checker),
		new PIDDataRow(188743772, Version12, NoMinus1Checker),
		new PIDDataRow(188743811, Version12, NoMinus1Checker),
		new PIDDataRow(188743751, Version12, NoMinus1Checker),
		new PIDDataRow(188743839, Version12, NoMinus1Checker),
		new PIDDataRow(188744079, Version12, NoMinus1Checker),
		new PIDDataRow(188743762, Version12, NoMinus1Checker),
		new PIDDataRow(188744116, Version12, NoMinus1Checker),
		new PIDDataRow(188743789, Version12, NoMinus1Checker),
		new PIDDataRow(188743809, Version12, NoMinus1Checker),
		new PIDDataRow(188743884, Version12, NoMinus1Checker),
		new PIDDataRow(188743912, Version12, NoMinus1Checker),
		new PIDDataRow(188743812, Version12, NoMinus1Checker),
		new PIDDataRow(188743891, Version12, NoMinus1Checker),
		new PIDDataRow(188743879, Version12, NoMinus1Checker),
		new PIDDataRow(188743926, Version12, NoMinus1Checker),
		new PIDDataRow(188743932, Version12, NoMinus1Checker),
		new PIDDataRow(188743933, Version12, NoMinus1Checker),
		new PIDDataRow(188744076, Version12, NoMinus1Checker),
		new PIDDataRow(188744159, Version12, NoMinus1Checker),
		new PIDDataRow(188743813, Version12, NoMinus1Checker),
		new PIDDataRow(188744057, Version12, NoMinus1Checker),
		new PIDDataRow(188743778, Version12, NoMinus1Checker),
		new PIDDataRow(188744959, Version14, NoMinus1Checker),
		new PIDDataRow(188744960, Version14, NoMinus1Checker),
		new PIDDataRow(188744973, Version14, NoMinus1Checker),
		new PIDDataRow(188745065, Version15, NoMinus1Checker)
	};

	private static PIDDataRow[] LinkBoolDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(239075336, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] CustomFieldBoolDataRows = new PIDDataRow[7]
	{
		new PIDDataRow(76, Version12, NoMinus1Checker),
		new PIDDataRow(82, Version12, NoMinus1Checker),
		new PIDDataRow(65, Version12, NoMinus1Checker),
		new PIDDataRow(85, Version12, NoMinus1Checker),
		new PIDDataRow(86, Version12, NoMinus1Checker),
		new PIDDataRow(87, Version12, NoMinus1Checker),
		new PIDDataRow(90, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableBoolDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(2, Version12, NoMinus1Checker),
		new PIDDataRow(9, Version14, NoMinus1Checker),
		new PIDDataRow(10, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableMasksBoolDataRows = new PIDDataRow[0];

	private static PIDDataRow[] LookupTableStructureBoolDataRows = new PIDDataRow[0];

	private int[] _calendarBoolPids;

	private int[] _projectBoolPids;

	private int[] _resourceBoolPids;

	private int[] _taskBoolPids;

	private int[] _assignmentBoolPids;

	private int[] _linkBoolPids;

	private int[] _enterpriseCalendarBoolPids;

	private int[] _enterpriseResourceBoolPids;

	private int[] _enterpriseAssignmentBoolPids;

	private int[] _customfieldBoolPids;

	private int[] _lookupTableBoolPids;

	private int[] _lookupTableStructBoolPids;

	private int[] _lookupTableMaskBoolPids;

	private static PIDDataRow[] CalendarNonBoolDataRows = new PIDDataRow[4]
	{
		new PIDDataRow(222298143, Version12, NoMinus1Checker),
		new PIDDataRow(222298113, Version12, NoMinus1Checker),
		new PIDDataRow(222298120, Version12, NoMinus1Checker),
		new PIDDataRow(222298141, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_CalendarNonBoolDataRows = CalendarNonBoolDataRows;

	private static PIDDataRow[] ProjectNonBoolDataRows = new PIDDataRow[40]
	{
		new PIDDataRow(37748736, Version12, NoMinus1Checker),
		new PIDDataRow(37748737, Version12, NoMinus1Checker),
		new PIDDataRow(37748738, Version12, NoMinus1Checker),
		new PIDDataRow(37748739, Version12, NoMinus1Checker),
		new PIDDataRow(37748744, Version12, NoMinus1Checker),
		new PIDDataRow(37748745, Version12, NoMinus1Checker),
		new PIDDataRow(37748748, Version12, NoMinus1Checker),
		new PIDDataRow(37748749, Version12, NoMinus1Checker),
		new PIDDataRow(37753794, Version12, NoMinus1Checker),
		new PIDDataRow(37748752, Version12, NoMinus1Checker),
		new PIDDataRow(37748753, Version12, NoMinus1Checker),
		new PIDDataRow(37748754, Version12, NoMinus1Checker),
		new PIDDataRow(37753787, Version12, NoMinus1Checker),
		new PIDDataRow(37748756, Version12, NoMinus1Checker),
		new PIDDataRow(37748757, Version12, NoMinus1Checker),
		new PIDDataRow(37748758, Version12, NoMinus1Checker),
		new PIDDataRow(37748764, Version12, NoMinus1Checker),
		new PIDDataRow(37748765, Version12, NoMinus1Checker),
		new PIDDataRow(37748766, Version12, NoMinus1Checker),
		new PIDDataRow(37748767, Version12, NoMinus1Checker),
		new PIDDataRow(37748768, Version12, NoMinus1Checker),
		new PIDDataRow(37748769, Version12, NoMinus1Checker),
		new PIDDataRow(37748773, Version12, NoMinus1Checker),
		new PIDDataRow(37748780, Version12, NoMinus1Checker),
		new PIDDataRow(37748785, Version12, NoMinus1Checker),
		new PIDDataRow(37748805, Version12, NoMinus1Checker),
		new PIDDataRow(37748807, Version12, NoMinus1Checker),
		new PIDDataRow(37748833, Version12, NoMinus1Checker),
		new PIDDataRow(37753736, Version12, NoMinus1Checker),
		new PIDDataRow(37753743, Version12, NoMinus1Checker),
		new PIDDataRow(37753779, Version12, NoMinus1Checker),
		new PIDDataRow(37748809, Version12, NoMinus1Checker),
		new PIDDataRow(37753795, Version12, NoMinus1Checker),
		new PIDDataRow(37753789, Version12, NoMinus1Checker),
		new PIDDataRow(37753790, Version12, NoMinus1Checker),
		new PIDDataRow(37753792, Version12, NoMinus1Checker),
		new PIDDataRow(37753796, Version12, NoMinus1Checker),
		new PIDDataRow(37753812, Version15, NoMinus1Checker),
		new PIDDataRow(37753819, Version16Tap2, NoMinus1Checker),
		new PIDDataRow(37753820, Version16Tap2, NoMinus1Checker)
	};

	private static PIDDataRow[] ResourceNonBoolDataRows = new PIDDataRow[60]
	{
		new PIDDataRow(205521628, Version12, NoMinus1Checker),
		new PIDDataRow(205520897, Version12, NoMinus1Checker),
		new PIDDataRow(205520898, Version12, NoMinus1Checker),
		new PIDDataRow(205520900, Version12, NoMinus1Checker),
		new PIDDataRow(205520902, Version12, NoMinus1Checker),
		new PIDDataRow(205520903, Version12, NoMinus1Checker),
		new PIDDataRow(205520907, Version12, NoMinus1Checker),
		new PIDDataRow(205520908, Version12, NoMinus1Checker),
		new PIDDataRow(205520909, Version12, NoMinus1Checker),
		new PIDDataRow(205520910, Version12, NoMinus1Checker),
		new PIDDataRow(205520912, Version12, NoMinus1Checker),
		new PIDDataRow(205520914, Version12, NoMinus1Checker),
		new PIDDataRow(205520915, Version12, NoMinus1Checker),
		new PIDDataRow(205520916, Version12, NoMinus1Checker),
		new PIDDataRow(205520917, Version12, NoMinus1Checker),
		new PIDDataRow(205520918, Version12, NoMinus1Checker),
		new PIDDataRow(205520922, Version12, NoMinus1Checker),
		new PIDDataRow(205520925, Version12, NoMinus1Checker),
		new PIDDataRow(205520934, Version12, NoMinus1Checker),
		new PIDDataRow(205520935, Version12, NoMinus1Checker),
		new PIDDataRow(205520936, Version12, NoMinus1Checker),
		new PIDDataRow(205520943, Version12, NoMinus1Checker),
		new PIDDataRow(205520944, Version12, NoMinus1Checker),
		new PIDDataRow(205520945, Version12, NoMinus1Checker),
		new PIDDataRow(205520947, Version12, NoMinus1Checker),
		new PIDDataRow(205520948, Version12, NoMinus1Checker),
		new PIDDataRow(205520949, Version12, NoMinus1Checker),
		new PIDDataRow(205520953, Version12, NoMinus1Checker),
		new PIDDataRow(205520954, Version12, NoMinus1Checker),
		new PIDDataRow(205520966, Version12, NoMinus1Checker),
		new PIDDataRow(205520967, Version12, NoMinus1Checker),
		new PIDDataRow(205521148, Version12, NoMinus1Checker),
		new PIDDataRow(205521168, Version12, NoMinus1Checker),
		new PIDDataRow(205521195, Version12, NoMinus1Checker),
		new PIDDataRow(205521595, Version12, NoMinus1Checker),
		new PIDDataRow(205521621, Version12, NoMinus1Checker),
		new PIDDataRow(205521627, Version12, NoMinus1Checker),
		new PIDDataRow(205521629, Version12, NoMinus1Checker),
		new PIDDataRow(205521172, Version12, NoMinus1Checker),
		new PIDDataRow(205521161, Version12, NoMinus1Checker),
		new PIDDataRow(205521158, Version12, NoMinus1Checker),
		new PIDDataRow(205521034, Version12, NoMinus1Checker),
		new PIDDataRow(205521035, Version12, NoMinus1Checker),
		new PIDDataRow(205521036, Version12, NoMinus1Checker),
		new PIDDataRow(205520906, Version12, NoMinus1Checker),
		new PIDDataRow(205520899, Version12, NoMinus1Checker),
		new PIDDataRow(205521339, Version12, NoMinus1Checker),
		new PIDDataRow(205520931, Version12, NoMinus1Checker),
		new PIDDataRow(205521164, Version12, NoMinus1Checker),
		new PIDDataRow(205520950, Version12, NoMinus1Checker),
		new PIDDataRow(205520924, Version12, NoMinus1Checker),
		new PIDDataRow(205521197, Version12, NoMinus1Checker),
		new PIDDataRow(205520919, Version12, NoMinus1Checker),
		new PIDDataRow(205520920, Version12, NoMinus1Checker),
		new PIDDataRow(205521635, Version12, NoMinus1Checker),
		new PIDDataRow(205521636, Version12, NoMinus1Checker),
		new PIDDataRow(205521649, Version12, NoMinus1Checker),
		new PIDDataRow(205521650, Version12, NoMinus1Checker),
		new PIDDataRow(205521207, Version12, NoMinus1Checker),
		new PIDDataRow(205521697, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_ResourceNonBoolDataRows = new PIDDataRow[33]
	{
		new PIDDataRow(205520897, Version12, NoMinus1Checker),
		new PIDDataRow(205520898, Version12, NoMinus1Checker),
		new PIDDataRow(205520900, Version12, NoMinus1Checker),
		new PIDDataRow(205520902, Version12, NoMinus1Checker),
		new PIDDataRow(205520903, Version12, NoMinus1Checker),
		new PIDDataRow(205520915, Version12, NoMinus1Checker),
		new PIDDataRow(205520916, Version12, NoMinus1Checker),
		new PIDDataRow(205520953, Version12, NoMinus1Checker),
		new PIDDataRow(205520954, Version12, NoMinus1Checker),
		new PIDDataRow(205520966, Version12, NoMinus1Checker),
		new PIDDataRow(205520967, Version12, NoMinus1Checker),
		new PIDDataRow(205521148, Version12, NoMinus1Checker),
		new PIDDataRow(205521168, Version12, NoMinus1Checker),
		new PIDDataRow(205521195, Version12, NoMinus1Checker),
		new PIDDataRow(205521595, Version12, NoMinus1Checker),
		new PIDDataRow(205521621, Version12, NoMinus1Checker),
		new PIDDataRow(205521629, Version12, NoMinus1Checker),
		new PIDDataRow(205521172, Version12, NoMinus1Checker),
		new PIDDataRow(205520914, Version12, NoMinus1Checker),
		new PIDDataRow(205520925, Version12, NoMinus1Checker),
		new PIDDataRow(205521161, Version12, NoMinus1Checker),
		new PIDDataRow(205521158, Version12, NoMinus1Checker),
		new PIDDataRow(205521034, Version12, NoMinus1Checker),
		new PIDDataRow(205521035, Version12, NoMinus1Checker),
		new PIDDataRow(205521036, Version12, NoMinus1Checker),
		new PIDDataRow(205520906, Version12, NoMinus1Checker),
		new PIDDataRow(205520899, Version12, NoMinus1Checker),
		new PIDDataRow(205521339, Version12, NoMinus1Checker),
		new PIDDataRow(205520931, Version12, NoMinus1Checker),
		new PIDDataRow(205521635, Version12, NoMinus1Checker),
		new PIDDataRow(205521636, Version12, NoMinus1Checker),
		new PIDDataRow(205521207, Version12, NoMinus1Checker),
		new PIDDataRow(205521697, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] TaskNonBoolDataRows = new PIDDataRow[92]
	{
		new PIDDataRow(188744829, Version12, NoMinus1Checker),
		new PIDDataRow(188743715, Version12, NoMinus1Checker),
		new PIDDataRow(188743716, Version12, NoMinus1Checker),
		new PIDDataRow(188743694, Version12, NoMinus1Checker),
		new PIDDataRow(188744824, Version12, NoMinus1Checker),
		new PIDDataRow(188743692, Version12, NoMinus1Checker),
		new PIDDataRow(188743710, Version12, NoMinus1Checker),
		new PIDDataRow(188744121, Version12, NoMinus1Checker),
		new PIDDataRow(188743680, Version12, NoMinus1Checker),
		new PIDDataRow(188743682, Version12, NoMinus1Checker),
		new PIDDataRow(188743684, Version12, NoMinus1Checker),
		new PIDDataRow(188743685, Version12, NoMinus1Checker),
		new PIDDataRow(188743687, Version12, NoMinus1Checker),
		new PIDDataRow(188743688, Version12, NoMinus1Checker),
		new PIDDataRow(188743690, Version12, NoMinus1Checker),
		new PIDDataRow(188743695, Version12, NoMinus1Checker),
		new PIDDataRow(188743697, Version12, NoMinus1Checker),
		new PIDDataRow(188743698, Version12, NoMinus1Checker),
		new PIDDataRow(188743700, Version12, NoMinus1Checker),
		new PIDDataRow(188743701, Version12, NoMinus1Checker),
		new PIDDataRow(188743702, Version12, NoMinus1Checker),
		new PIDDataRow(188743705, Version12, NoMinus1Checker),
		new PIDDataRow(188743708, Version12, NoMinus1Checker),
		new PIDDataRow(188743709, Version12, NoMinus1Checker),
		new PIDDataRow(188743711, Version12, NoMinus1Checker),
		new PIDDataRow(188743712, Version12, NoMinus1Checker),
		new PIDDataRow(188743713, Version12, NoMinus1Checker),
		new PIDDataRow(188743717, Version12, NoMinus1Checker),
		new PIDDataRow(188743718, Version12, NoMinus1Checker),
		new PIDDataRow(188743719, Version12, NoMinus1Checker),
		new PIDDataRow(188743720, Version12, NoMinus1Checker),
		new PIDDataRow(188743721, Version12, NoMinus1Checker),
		new PIDDataRow(188743722, Version12, NoMinus1Checker),
		new PIDDataRow(188743779, Version12, NoMinus1Checker),
		new PIDDataRow(188743780, Version12, NoMinus1Checker),
		new PIDDataRow(188743808, Version12, NoMinus1Checker),
		new PIDDataRow(188743844, Version12, NoMinus1Checker),
		new PIDDataRow(188743845, Version12, NoMinus1Checker),
		new PIDDataRow(188743848, Version12, NoMinus1Checker),
		new PIDDataRow(188743849, Version12, NoMinus1Checker),
		new PIDDataRow(188743850, Version12, NoMinus1Checker),
		new PIDDataRow(188743858, Version12, NoMinus1Checker),
		new PIDDataRow(188743861, Version12, NoMinus1Checker),
		new PIDDataRow(188743880, Version12, NoMinus1Checker),
		new PIDDataRow(188743929, Version12, NoMinus1Checker),
		new PIDDataRow(188744049, Version12, NoMinus1Checker),
		new PIDDataRow(188744050, Version12, NoMinus1Checker),
		new PIDDataRow(188744077, Version12, NoMinus1Checker),
		new PIDDataRow(188744117, Version12, NoMinus1Checker),
		new PIDDataRow(188744221, Version12, NoMinus1Checker),
		new PIDDataRow(188744799, Version12, NoMinus1Checker),
		new PIDDataRow(188744802, Version12, NoMinus1Checker),
		new PIDDataRow(188744831, Version12, NoMinus1Checker),
		new PIDDataRow(188743691, Version12, NoMinus1Checker),
		new PIDDataRow(188743800, Version12, NoMinus1Checker),
		new PIDDataRow(188743725, Version12, NoMinus1Checker),
		new PIDDataRow(188743726, Version12, NoMinus1Checker),
		new PIDDataRow(188744828, Version12, NoMinus1Checker),
		new PIDDataRow(188744052, Version12, NoMinus1Checker),
		new PIDDataRow(188744217, Version12, NoMinus1Checker),
		new PIDDataRow(188743763, Version12, NoMinus1Checker),
		new PIDDataRow(188743897, Version12, NoMinus1Checker),
		new PIDDataRow(188743898, Version12, NoMinus1Checker),
		new PIDDataRow(188743899, Version12, NoMinus1Checker),
		new PIDDataRow(188743774, Version12, NoMinus1Checker),
		new PIDDataRow(188744218, Version12, NoMinus1Checker),
		new PIDDataRow(188743693, Version12, NoMinus1Checker),
		new PIDDataRow(188744222, Version12, NoMinus1Checker),
		new PIDDataRow(188744119, Version12, NoMinus1Checker),
		new PIDDataRow(188743683, Version12, NoMinus1Checker),
		new PIDDataRow(188743689, Version12, NoMinus1Checker),
		new PIDDataRow(188744848, Version12, NoMinus1Checker),
		new PIDDataRow(188744849, Version12, NoMinus1Checker),
		new PIDDataRow(188744851, Version12, NoMinus1Checker),
		new PIDDataRow(188744852, Version12, NoMinus1Checker),
		new PIDDataRow(188743792, Version12, NoMinus1Checker),
		new PIDDataRow(188743846, Version12, NoMinus1Checker),
		new PIDDataRow(188743843, Version12, NoMinus1Checker),
		new PIDDataRow(188744118, Version12, NoMinus1Checker),
		new PIDDataRow(188744827, Version12, NoMinus1Checker),
		new PIDDataRow(188744826, Version12, NoMinus1Checker),
		new PIDDataRow(188744832, Version12, NoMinus1Checker),
		new PIDDataRow(188744833, Version12, NoMinus1Checker),
		new PIDDataRow(188744963, Version14, NoMinus1Checker),
		new PIDDataRow(188744964, Version14, NoMinus1Checker),
		new PIDDataRow(188744965, Version14, NoMinus1Checker),
		new PIDDataRow(188744966, Version14, NoMinus1Checker),
		new PIDDataRow(188744968, Version14, NoMinus1Checker),
		new PIDDataRow(188744969, Version14, NoMinus1Checker),
		new PIDDataRow(188744967, Version14, NoMinus1Checker),
		new PIDDataRow(188743799, Version14, NoMinus1Checker),
		new PIDDataRow(188744978, Version15, NoMinus1Checker)
	};

	private static PIDDataRow[] AssignmentNonBoolDataRows = new PIDDataRow[54]
	{
		new PIDDataRow(255853184, Version12, NoMinus1Checker),
		new PIDDataRow(255852551, Version12, NoMinus1Checker),
		new PIDDataRow(255852552, Version12, NoMinus1Checker),
		new PIDDataRow(255852553, Version12, NoMinus1Checker),
		new PIDDataRow(255852554, Version12, NoMinus1Checker),
		new PIDDataRow(255852555, Version12, NoMinus1Checker),
		new PIDDataRow(255852556, Version12, NoMinus1Checker),
		new PIDDataRow(255852557, Version12, NoMinus1Checker),
		new PIDDataRow(255852558, Version12, NoMinus1Checker),
		new PIDDataRow(255852564, Version12, NoMinus1Checker),
		new PIDDataRow(255852565, Version12, NoMinus1Checker),
		new PIDDataRow(255852569, Version12, NoMinus1Checker),
		new PIDDataRow(255852570, Version12, NoMinus1Checker),
		new PIDDataRow(255852572, Version12, NoMinus1Checker),
		new PIDDataRow(255852573, Version12, NoMinus1Checker),
		new PIDDataRow(255852574, Version12, NoMinus1Checker),
		new PIDDataRow(255852575, Version12, NoMinus1Checker),
		new PIDDataRow(255852578, Version12, NoMinus1Checker),
		new PIDDataRow(255852579, Version12, NoMinus1Checker),
		new PIDDataRow(255852580, Version12, NoMinus1Checker),
		new PIDDataRow(255852566, Version12, NoMinus1Checker),
		new PIDDataRow(255852567, Version12, NoMinus1Checker),
		new PIDDataRow(255852599, Version12, NoMinus1Checker),
		new PIDDataRow(255852615, Version12, NoMinus1Checker),
		new PIDDataRow(255852689, Version12, NoMinus1Checker),
		new PIDDataRow(255852806, Version12, NoMinus1Checker),
		new PIDDataRow(255852807, Version12, NoMinus1Checker),
		new PIDDataRow(255852814, Version12, NoMinus1Checker),
		new PIDDataRow(255853183, Version12, NoMinus1Checker),
		new PIDDataRow(255852571, Version12, NoMinus1Checker),
		new PIDDataRow(255852808, Version12, NoMinus1Checker),
		new PIDDataRow(255852568, Version12, NoMinus1Checker),
		new PIDDataRow(255853189, Version12, NoMinus1Checker),
		new PIDDataRow(255852549, Version12, NoMinus1Checker),
		new PIDDataRow(255852587, Version12, NoMinus1Checker),
		new PIDDataRow(255853149, Version12, NoMinus1Checker),
		new PIDDataRow(255853209, Version12, NoMinus1Checker),
		new PIDDataRow(255853210, Version12, NoMinus1Checker),
		new PIDDataRow(255852791, Version12, NoMinus1Checker),
		new PIDDataRow(255852696, Version12, NoMinus1Checker),
		new PIDDataRow(255852697, Version12, NoMinus1Checker),
		new PIDDataRow(255852698, Version12, NoMinus1Checker),
		new PIDDataRow(255852623, Version12, NoMinus1Checker),
		new PIDDataRow(255852815, Version12, NoMinus1Checker),
		new PIDDataRow(255852581, Version12, NoMinus1Checker),
		new PIDDataRow(255852792, Version12, NoMinus1Checker),
		new PIDDataRow(255852582, Version12, NoMinus1Checker),
		new PIDDataRow(255853211, Version12, NoMinus1Checker),
		new PIDDataRow(255853212, Version12, NoMinus1Checker),
		new PIDDataRow(255853213, Version12, NoMinus1Checker),
		new PIDDataRow(255853214, Version12, NoMinus1Checker),
		new PIDDataRow(255852624, Version12, NoMinus1Checker),
		new PIDDataRow(255853153, Version12, NoMinus1Checker),
		new PIDDataRow(255852583, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_AssignmentNonBoolDataRows = new PIDDataRow[34]
	{
		new PIDDataRow(255853184, Version12, NoMinus1Checker),
		new PIDDataRow(255852551, Version12, NoMinus1Checker),
		new PIDDataRow(255852552, Version12, NoMinus1Checker),
		new PIDDataRow(255852553, Version12, NoMinus1Checker),
		new PIDDataRow(255852554, Version12, NoMinus1Checker),
		new PIDDataRow(255852555, Version12, NoMinus1Checker),
		new PIDDataRow(255852556, Version12, NoMinus1Checker),
		new PIDDataRow(255852557, Version12, NoMinus1Checker),
		new PIDDataRow(255852558, Version12, NoMinus1Checker),
		new PIDDataRow(255852564, Version12, NoMinus1Checker),
		new PIDDataRow(255852565, Version12, NoMinus1Checker),
		new PIDDataRow(255852569, Version12, NoMinus1Checker),
		new PIDDataRow(255852570, Version12, NoMinus1Checker),
		new PIDDataRow(255852572, Version12, NoMinus1Checker),
		new PIDDataRow(255852573, Version12, NoMinus1Checker),
		new PIDDataRow(255852574, Version12, NoMinus1Checker),
		new PIDDataRow(255852575, Version12, NoMinus1Checker),
		new PIDDataRow(255852566, Version12, NoMinus1Checker),
		new PIDDataRow(255852567, Version12, NoMinus1Checker),
		new PIDDataRow(255852599, Version12, NoMinus1Checker),
		new PIDDataRow(255852615, Version12, NoMinus1Checker),
		new PIDDataRow(255852689, Version12, NoMinus1Checker),
		new PIDDataRow(255852806, Version12, NoMinus1Checker),
		new PIDDataRow(255852807, Version12, NoMinus1Checker),
		new PIDDataRow(255852814, Version12, NoMinus1Checker),
		new PIDDataRow(255853182, Version12, NoMinus1Checker),
		new PIDDataRow(255853183, Version12, NoMinus1Checker),
		new PIDDataRow(255852571, Version12, NoMinus1Checker),
		new PIDDataRow(255852808, Version12, NoMinus1Checker),
		new PIDDataRow(255852568, Version12, NoMinus1Checker),
		new PIDDataRow(255852692, Version12, NoMinus1Checker),
		new PIDDataRow(255853088, Version12, NoMinus1Checker),
		new PIDDataRow(255852624, Version12, NoMinus1Checker),
		new PIDDataRow(255853153, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LinkNonBoolDataRows = new PIDDataRow[4]
	{
		new PIDDataRow(239075352, Version12, NoMinus1Checker),
		new PIDDataRow(239075335, Version12, NoMinus1Checker),
		new PIDDataRow(239075337, Version12, NoMinus1Checker),
		new PIDDataRow(239075338, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] CustomFieldNonBoolDataRows = new PIDDataRow[11]
	{
		new PIDDataRow(62, Version12, NoMinus1Checker),
		new PIDDataRow(13, Version12, NoMinus1Checker),
		new PIDDataRow(81, Version12, NoMinus1Checker),
		new PIDDataRow(79, Version12, NoMinus1Checker),
		new PIDDataRow(83, Version12, NoMinus1Checker),
		new PIDDataRow(84, Version12, NoMinus1Checker),
		new PIDDataRow(72, Version12, NoMinus1Checker),
		new PIDDataRow(73, Version12, NoMinus1Checker),
		new PIDDataRow(74, Version12, NoMinus1Checker),
		new PIDDataRow(71, Version12, NoMinus1Checker),
		new PIDDataRow(89, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(3, Version12, NoMinus1Checker),
		new PIDDataRow(8, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableMaskNonBoolDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(7, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableStructureNonBoolDataRows = new PIDDataRow[9]
	{
		new PIDDataRow(373293080, Version12, NoMinus1Checker),
		new PIDDataRow(373293076, Version12, NoMinus1Checker),
		new PIDDataRow(373293077, Version12, NoMinus1Checker),
		new PIDDataRow(373293078, Version12, NoMinus1Checker),
		new PIDDataRow(373293064, Version12, NoMinus1Checker),
		new PIDDataRow(373293084, Version12, NoMinus1Checker),
		new PIDDataRow(373293083, Version12, NoMinus1Checker),
		new PIDDataRow(373293079, Version12, NoMinus1Checker),
		new PIDDataRow(373293086, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] EditNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(641728514, Version12, NoMinus1Checker),
		new PIDDataRow(641733572, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] MapNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(557842434, Version12, NoMinus1Checker),
		new PIDDataRow(557847492, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] UDMNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(658505730, Version12, NoMinus1Checker),
		new PIDDataRow(658510788, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] VBANonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(725614594, Version12, NoMinus1Checker),
		new PIDDataRow(725619652, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] TableNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(541065218, Version12, NoMinus1Checker),
		new PIDDataRow(541070276, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ViewNonBoolDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(574619650, Version12, NoMinus1Checker),
		new PIDDataRow(574624708, Version12, NoMinus1Checker),
		new PIDDataRow(574619695, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] FilterNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(541065218, Version12, NoMinus1Checker),
		new PIDDataRow(541070276, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ReportNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(591396866, Version12, NoMinus1Checker),
		new PIDDataRow(591401924, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] DrawingNonBoolDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(792723458, Version14, NoMinus1Checker),
		new PIDDataRow(792728516, Version14, NoMinus1Checker),
		new PIDDataRow(792723466, Version14, NoMinus1Checker)
	};

	private static PIDDataRow[] GroupNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(759169026, Version12, NoMinus1Checker),
		new PIDDataRow(759174084, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] CommandBarNonBoolDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(692060162, Version12, NoMinus1Checker),
		new PIDDataRow(692065220, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] SprintNonBoolDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(1044381710, Version15, NoMinus1Checker)
	};

	private static PIDDataRow[] BoardColumnNonBoolDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(1010827274, Version15, NoMinus1Checker)
	};

	private int[] _calendarNonBoolPids;

	private int[] _projectNonBoolPids;

	private int[] _resourceNonBoolPids;

	private int[] _taskNonBoolPids;

	private int[] _assignmentNonBoolPids;

	private int[] _linkNonBoolPids;

	private int[] _enterpriseCalendarNonBoolPids;

	private int[] _enterpriseResourceNonBoolPids;

	private int[] _enterpriseAssignmentNonBoolPids;

	private int[] _customfieldNonBoolPids;

	private int[] _lookupTableNonBoolPids;

	private int[] _lookupTableStructNonBoolPids;

	private int[] _lookupTableMaskNonBoolPids;

	private int[] _editNonBoolPids;

	private int[] _reportNonBoolPids;

	private int[] _udmNonBoolPids;

	private int[] _commandBarNonBoolPids;

	private int[] _groupNonBoolPids;

	private int[] _mapNonBoolPids;

	private int[] _tableNonBoolPids;

	private int[] _vbaNonBoolPids;

	private int[] _viewNonBoolPids;

	private int[] _filterNonBoolPids;

	private int[] _drawingNonBoolPids;

	private int[] _sprintNonBoolPids;

	private int[] _boardColumnNonBoolPids;

	private static PIDDataRow[] CalendarFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(222298139, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_CalendarFixedDataRows = CalendarFixedDataRows;

	private static PIDDataRow[] ProjectFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(37748777, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] AssignmentFixedDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(255853180, Version12, NoMinus1Checker),
		new PIDDataRow(255853182, Version12, NoMinus1Checker),
		new PIDDataRow(255853181, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_AssignmentFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(255853180, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ResourceFixedDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(205521624, Version12, NoMinus1Checker),
		new PIDDataRow(205521626, Version12, NoMinus1Checker),
		new PIDDataRow(205520923, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] Ent_ResourceFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(205521624, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] TaskFixedDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(188744823, Version12, NoMinus1Checker),
		new PIDDataRow(188744825, Version12, NoMinus1Checker),
		new PIDDataRow(188743766, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LinkFixedDataRows = new PIDDataRow[3]
	{
		new PIDDataRow(239075349, Version12, NoMinus1Checker),
		new PIDDataRow(239075350, Version12, NoMinus1Checker),
		new PIDDataRow(239075351, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] EditDBFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(641728574, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] MapFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(557842464, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] UDMFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(658505738, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] VBAFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(725614606, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] TableFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(541065226, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ViewFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(574619691, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] FilterFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(541065226, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] ReportFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(591396879, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] GroupFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(759169034, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] CommandBarFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(692060177, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] DrawingFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(792723463, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] CustomFieldFixedDataRows = new PIDDataRow[5]
	{
		new PIDDataRow(80, Version12, NoMinus1Checker),
		new PIDDataRow(13107, Version12, NoMinus1Checker),
		new PIDDataRow(1, Version12, NoMinus1Checker),
		new PIDDataRow(44, Version12, NoMinus1Checker),
		new PIDDataRow(77, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(1, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableMaskFixedDataRows = new PIDDataRow[4]
	{
		new PIDDataRow(1, Version12, NoMinus1Checker),
		new PIDDataRow(4, Version12, NoMinus1Checker),
		new PIDDataRow(5, Version12, NoMinus1Checker),
		new PIDDataRow(6, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] LookupTableStructureFixedDataRows = new PIDDataRow[2]
	{
		new PIDDataRow(373293075, Version12, NoMinus1Checker),
		new PIDDataRow(373293081, Version12, NoMinus1Checker)
	};

	private static PIDDataRow[] SprintFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(1044381698, Version15, NoMinus1Checker)
	};

	private static PIDDataRow[] BoardColumnFixedDataRows = new PIDDataRow[1]
	{
		new PIDDataRow(1010827266, Version15, NoMinus1Checker)
	};

	private int[] _calemdarFixedPids;

	private int[] _projectFixedPids;

	private int[] _resourceFixedPids;

	private int[] _taskFixedPids;

	private int[] _assignmentFixedPids;

	private int[] _linkFixedPids;

	private int[] _enterpriseCalendarFixedPids;

	private int[] _enterpriseResourceFixedPids;

	private int[] _enterpriseAssignmentFixedPids;

	private int[] _customFieldFixedPids;

	private int[] _lookupTableFixedPids;

	private int[] _lookupTableStructFixedPids;

	private int[] _lookupTableMaskFixedPids;

	private int[] _editFixedPids;

	private int[] _reportFixedPids;

	private int[] _udmFixedPids;

	private int[] _commandBarFixedPids;

	private int[] _groupFixedPids;

	private int[] _mapFixedPids;

	private int[] _tableFixedPids;

	private int[] _vbaFixedPids;

	private int[] _viewFixedPids;

	private int[] _filterFixedPids;

	private int[] _drawingFixedPids;

	private int[] _sprintFixedPids;

	private int[] _boardColumnFixedPids;

	private static readonly int[] Project_CustomRow_Fixed_PIDs = new int[1] { 37748777 };

	private static readonly int[] Assignment_CustomRow_Fixed_PIDs = new int[1] { 255853180 };

	private static readonly int[] Resource_CustomRow_Fixed_PIDs = new int[1] { 205521624 };

	private static readonly int[] Ent_Resource_CustomRow_Fixed_PIDs = Resource_CustomRow_Fixed_PIDs;

	private static readonly int[] Task_CustomRow_Fixed_PIDs = new int[1] { 188744823 };

	private static readonly string[] _customFieldValuesColumns = new string[11]
	{
		"MD_PROP_ID", "MD_PROP_UID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT", "DATE_VALUE", "CODE_VALUE", "TEXT_VALUE",
		"INDICATOR_VALUE"
	};

	private static readonly int[] Assignment_Baseline_Fixed_PIDs = new int[1] { 255853180 };

	private static readonly int[] Resource_Baseline_Fixed_PIDs = new int[1] { 205521624 };

	private static readonly int[] Task_Baseline_Fixed_PIDs = new int[1] { 188744823 };

	private static readonly int[] Task_Baseline_Start_PIDs = new int[11]
	{
		188743723, 188744162, 188744173, 188744184, 188744195, 188744206, 188744224, 188744235, 188744246, 188744257,
		188744268
	};

	private static readonly int[] Task_Baseline_Finish_PIDs = new int[11]
	{
		188743724, 188744163, 188744174, 188744185, 188744196, 188744207, 188744225, 188744236, 188744247, 188744258,
		188744269
	};

	private static readonly int[] Task_Baseline_Cost_PIDs = new int[11]
	{
		188743686, 188744164, 188744175, 188744186, 188744197, 188744208, 188744226, 188744237, 188744248, 188744259,
		188744270
	};

	private static readonly int[] Task_Baseline_Fixed_Cost_PIDs = new int[11]
	{
		188744160, 188744169, 188744180, 188744191, 188744202, 188744213, 188744231, 188744242, 188744253, 188744264,
		188744275
	};

	private static readonly int[] Task_Baseline_Fixed_Cost_Accrual_PIDs = new int[11]
	{
		188744853, 188744860, 188744867, 188744874, 188744881, 188744888, 188744895, 188744902, 188744909, 188744916,
		188744923
	};

	private static readonly int[] Task_Baseline_Commitment_Start_PIDs = new int[11]
	{
		188744854, 188744861, 188744868, 188744875, 188744882, 188744889, 188744896, 188744903, 188744910, 188744917,
		188744924
	};

	private static readonly int[] Task_Baseline_Commitment_Finish_PIDs = new int[11]
	{
		188744855, 188744862, 188744869, 188744876, 188744883, 188744890, 188744897, 188744904, 188744911, 188744918,
		188744925
	};

	private static readonly int[] Task_Baseline_Budget_Work_PIDs = new int[11]
	{
		188744856, 188744863, 188744870, 188744877, 188744884, 188744891, 188744898, 188744905, 188744912, 188744919,
		188744926
	};

	private static readonly int[] Task_Baseline_Budget_Cost_PIDs = new int[11]
	{
		188744857, 188744864, 188744871, 188744878, 188744885, 188744892, 188744899, 188744906, 188744913, 188744920,
		188744927
	};

	private static readonly int[] Task_Baseline_Work_PIDs = new int[11]
	{
		188743681, 188744165, 188744176, 188744187, 188744198, 188744209, 188744227, 188744238, 188744249, 188744260,
		188744271
	};

	private static readonly int[] Task_Baseline_Duration_PIDs = new int[11]
	{
		188743707, 188744167, 188744178, 188744189, 188744200, 188744211, 188744229, 188744240, 188744251, 188744262,
		188744273
	};

	private static readonly int[] Task_Baseline_Duration_Format_PIDs = new int[11]
	{
		188743859, 188744168, 188744179, 188744190, 188744201, 188744212, 188744230, 188744241, 188744252, 188744263,
		188744274
	};

	private static readonly int[] Task_Baseline_Contour_Data_PIDs = new int[11]
	{
		188744834, 188744835, 188744836, 188744837, 188744838, 188744839, 188744840, 188744841, 188744842, 188744843,
		188744844
	};

	private static readonly int[] Task_Baseline_Freeform_Start_Date_PIDs = new int[11]
	{
		188744979, 188744982, 188744985, 188744988, 188744991, 188744994, 188744997, 188745000, 188745003, 188745006,
		188745009
	};

	private static readonly int[] Task_Baseline_Freeform_Finish_Date_PIDs = new int[11]
	{
		188744980, 188744983, 188744986, 188744989, 188744992, 188744995, 188744998, 188745001, 188745004, 188745007,
		188745010
	};

	private static readonly int[] Task_Baseline_Freeform_Duration_PIDs = new int[11]
	{
		188744981, 188744984, 188744987, 188744990, 188744993, 188744996, 188744999, 188745002, 188745005, 188745008,
		188745011
	};

	private static readonly int[] Task_Baseline_PIDs = InitializeTaskBaselineProperties();

	private static Dictionary<int, Property> TaskBaselinePropertyPrototypes = InitializeTaskBaselinePropertyPrototypes();

	private static Dictionary<int, short> TaskBaselineNumbers = InitializeTaskBaselineNumbers();

	private static readonly int[] Resource_Baseline_Cost_PIDs = new int[11]
	{
		205520913, 205521239, 205521249, 205521259, 205521269, 205521279, 205521289, 205521299, 205521309, 205521319,
		205521329
	};

	private static readonly int[] Resource_Baseline_Work_PIDs = new int[11]
	{
		205520911, 205521238, 205521248, 205521258, 205521268, 205521278, 205521288, 205521298, 205521308, 205521318,
		205521328
	};

	private static readonly int[] Resource_Baseline_Budget_Work_PIDs = new int[11]
	{
		205521652, 205521656, 205521660, 205521664, 205521668, 205521672, 205521676, 205521680, 205521684, 205521688,
		205521692
	};

	private static readonly int[] Resource_Baseline_Budget_Cost_PIDs = new int[11]
	{
		205521653, 205521657, 205521661, 205521665, 205521669, 205521673, 205521677, 205521681, 205521685, 205521689,
		205521693
	};

	private static readonly int[] Resource_Baseline_Contour_Data_PIDs = new int[11]
	{
		205521637, 205521638, 205521639, 205521640, 205521641, 205521642, 205521643, 205521644, 205521645, 205521646,
		205521647
	};

	private static readonly int[] Resource_Baseline_PIDs = InitializeResourceBaselineProperties();

	private static Dictionary<int, Property> ResourceBaselinePropertyPrototypes = InitializeResourceBaselinePropertyPrototypes();

	private static Dictionary<int, short> ResourceBaselineNumbers = InitializeResourceBaselineNumbers();

	private static readonly int[] Assignment_Baseline_Start_PIDs = new int[11]
	{
		255852690, 255852839, 255852848, 255852857, 255852866, 255852875, 255852884, 255852893, 255852902, 255852911,
		255852920
	};

	private static readonly int[] Assignment_Baseline_Finish_PIDs = new int[11]
	{
		255852691, 255852840, 255852849, 255852858, 255852867, 255852876, 255852885, 255852894, 255852903, 255852912,
		255852921
	};

	private static readonly int[] Assignment_Baseline_Work_PIDs = new int[11]
	{
		255852560, 255852833, 255852842, 255852851, 255852860, 255852869, 255852878, 255852887, 255852896, 255852905,
		255852914
	};

	private static readonly int[] Assignment_Baseline_Cost_PIDs = new int[11]
	{
		255852576, 255852834, 255852843, 255852852, 255852861, 255852870, 255852879, 255852888, 255852897, 255852906,
		255852915
	};

	private static readonly int[] Assignment_Baseline_Cost_Per_Use_PIDs = new int[11]
	{
		255852811, 255852841, 255852850, 255852859, 255852868, 255852877, 255852886, 255852895, 255852904, 255852913,
		255852922
	};

	private static readonly int[] Assignment_Baseline_Budget_Work_PIDs = new int[11]
	{
		255853217, 255853221, 255853225, 255853229, 255853233, 255853237, 255853241, 255853245, 255853249, 255853253,
		255853257
	};

	private static readonly int[] Assignment_Baseline_Budget_Cost_PIDs = new int[11]
	{
		255853218, 255853222, 255853226, 255853230, 255853234, 255853238, 255853242, 255853246, 255853250, 255853254,
		255853258
	};

	private static readonly int[] Assignment_Baseline_Contour_Data_PIDs = new int[11]
	{
		255853197, 255853198, 255853199, 255853200, 255853201, 255853202, 255853203, 255853204, 255853205, 255853206,
		255853207
	};

	private static readonly int[] Assignment_Baseline_PIDs = InitializeAssigmentBaselineProperties();

	private static Dictionary<int, Property> AssignmentBaselinePropertyPrototypes = InitializeAssignmentBaselinePropertyPrototypes();

	private static Dictionary<int, short> AssignmentBaselineNumbers = InitializeAssignmentBaselineNumbers();

	private static Dictionary<string, int> BaselinePropertySqlNamesToPids = InitializeBaselinePropertySqlNamesToPids();

	private static Dictionary<int, string> BaselinePropertyPidsToSqlNames = InitializeBaselinePropertyPidsToSqlNames(BaselinePropertySqlNamesToPids);

	private Dictionary<string, string> _baselineEstimatePidsToScheduled;

	private Dictionary<string, string> _baselineScheduledPidsToEstimate;

	private Dictionary<ContainerID, HashSet<int>> Valid_PIDs;

	public short DataFormatVersion
	{
		get
		{
			if (_version.Major == 12)
			{
				return 12;
			}
			return 14;
		}
	}

	public string[] CustomFieldValuesColumns => _customFieldValuesColumns;

	private Dictionary<string, string> BaselineScheduledPidsToEstimate
	{
		get
		{
			if (_baselineScheduledPidsToEstimate == null)
			{
				InitializeBaselineScheduledPidsToEstimate(null);
			}
			return _baselineScheduledPidsToEstimate;
		}
	}

	private Dictionary<string, string> BaselineEstimatePidsToScheduled
	{
		get
		{
			if (_baselineEstimatePidsToScheduled == null)
			{
				InitializeBaselineEstimatePidsToScheduled();
			}
			return _baselineEstimatePidsToScheduled;
		}
	}

	internal WinProjProjectData(System.Version clientVersion)
	{
		_version = clientVersion;
	}

	internal static int[] FillContainer(PIDDataRow[] dataRows, System.Version version, IProjectServerSqlSessionProvider provider)
	{
		int num = dataRows.Length - 1;
		while (num >= 0 && !dataRows[num].DoesMatch(version, provider))
		{
			num--;
		}
		if (num == -1)
		{
			return EmptyArrayOfPids;
		}
		int[] array = new int[num + 1];
		for (int i = 0; i <= num; i++)
		{
			array[i] = dataRows[i].Pid;
		}
		return array;
	}

	public int[] GetBooleanPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		switch (cntrId)
		{
		case ContainerID.Calendar:
			if (_calendarBoolPids == null)
			{
				_calendarBoolPids = FillContainer(CalendarBoolDataRows, _version, provider);
			}
			return _calendarBoolPids;
		case ContainerID.Project:
			if (_projectBoolPids == null)
			{
				_projectBoolPids = FillContainer(ProjectBoolDataRows, _version, provider);
			}
			return _projectBoolPids;
		case ContainerID.Resource:
			if (_resourceBoolPids == null)
			{
				_resourceBoolPids = FillContainer(ResourceBoolDataRows, _version, provider);
			}
			return _resourceBoolPids;
		case ContainerID.Task:
			if (_taskBoolPids == null)
			{
				_taskBoolPids = FillContainer(TaskBoolDataRows, _version, provider);
			}
			return _taskBoolPids;
		case ContainerID.Assignment:
			if (_assignmentBoolPids == null)
			{
				_assignmentBoolPids = FillContainer(AssignmentBoolDataRows, _version, provider);
			}
			return _assignmentBoolPids;
		case ContainerID.Link:
			if (_linkBoolPids == null)
			{
				_linkBoolPids = FillContainer(LinkBoolDataRows, _version, provider);
			}
			return _linkBoolPids;
		case ContainerID.EnterpriseCalendar:
			if (_enterpriseCalendarBoolPids == null)
			{
				_enterpriseCalendarBoolPids = FillContainer(CalendarBoolDataRows, _version, provider);
			}
			return _enterpriseCalendarBoolPids;
		case ContainerID.EnterpriseResource:
			if (_enterpriseResourceBoolPids == null)
			{
				_enterpriseResourceBoolPids = FillContainer(EntResourceBoolDataRows, _version, provider);
			}
			return _enterpriseResourceBoolPids;
		case ContainerID.EnterpriseAssignment:
			if (_enterpriseAssignmentBoolPids == null)
			{
				_enterpriseAssignmentBoolPids = FillContainer(EntAssignmentBoolDataRows, _version, provider);
			}
			return _enterpriseAssignmentBoolPids;
		case ContainerID.CustomField:
			if (_customfieldBoolPids == null)
			{
				_customfieldBoolPids = FillContainer(CustomFieldBoolDataRows, _version, provider);
			}
			return _customfieldBoolPids;
		case ContainerID.LookupTable:
			if (_lookupTableBoolPids == null)
			{
				_lookupTableBoolPids = FillContainer(LookupTableBoolDataRows, _version, provider);
			}
			return _lookupTableBoolPids;
		case ContainerID.LookupTableMask:
			if (_lookupTableMaskBoolPids == null)
			{
				_lookupTableMaskBoolPids = FillContainer(LookupTableMasksBoolDataRows, _version, provider);
			}
			return _lookupTableMaskBoolPids;
		case ContainerID.LookupTableStructure:
			if (_lookupTableStructBoolPids == null)
			{
				_lookupTableStructBoolPids = FillContainer(LookupTableStructureBoolDataRows, _version, provider);
			}
			return _lookupTableStructBoolPids;
		case ContainerID.EditDB:
		case ContainerID.Map:
		case ContainerID.UDM:
		case ContainerID.VBA:
		case ContainerID.Table:
		case ContainerID.View:
		case ContainerID.Filter:
		case ContainerID.Report:
		case ContainerID.Group:
		case ContainerID.Commandbar:
		case ContainerID.Drawing:
		case ContainerID.Sprint:
		case ContainerID.BoardColumn:
			return null;
		default:
			throw new ArgumentException("Cannot get boolean properties for unknown container " + cntrId, "cntrId");
		}
	}

	private static void MovePidToLast(int[] pidArray, int pidToMakeLast)
	{
		for (int i = pidArray.Length - 1; i >= 0; i--)
		{
			if (pidArray[i] == pidToMakeLast)
			{
				for (; i < pidArray.Length - 1; i++)
				{
					pidArray[i] = pidArray[i + 1];
				}
				pidArray[pidArray.Length - 1] = pidToMakeLast;
			}
		}
	}

	public int[] GetNonBooleanPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		switch (cntrId)
		{
		case ContainerID.Calendar:
			if (_calendarNonBoolPids == null)
			{
				_calendarNonBoolPids = FillContainer(CalendarNonBoolDataRows, _version, provider);
			}
			return _calendarNonBoolPids;
		case ContainerID.Project:
			if (_projectNonBoolPids == null)
			{
				_projectNonBoolPids = FillContainer(ProjectNonBoolDataRows, _version, provider);
				MovePidToLast(_projectNonBoolPids, 37753796);
			}
			return _projectNonBoolPids;
		case ContainerID.Resource:
			if (_resourceNonBoolPids == null)
			{
				_resourceNonBoolPids = FillContainer(ResourceNonBoolDataRows, _version, provider);
			}
			return _resourceNonBoolPids;
		case ContainerID.Task:
			if (_taskNonBoolPids == null)
			{
				_taskNonBoolPids = FillContainer(TaskNonBoolDataRows, _version, provider);
			}
			return _taskNonBoolPids;
		case ContainerID.Assignment:
			if (_assignmentNonBoolPids == null)
			{
				_assignmentNonBoolPids = FillContainer(AssignmentNonBoolDataRows, _version, provider);
			}
			return _assignmentNonBoolPids;
		case ContainerID.Link:
			if (_linkNonBoolPids == null)
			{
				_linkNonBoolPids = FillContainer(LinkNonBoolDataRows, _version, provider);
			}
			return _linkNonBoolPids;
		case ContainerID.EnterpriseCalendar:
			if (_enterpriseCalendarNonBoolPids == null)
			{
				_enterpriseCalendarNonBoolPids = FillContainer(Ent_CalendarNonBoolDataRows, _version, provider);
			}
			return _enterpriseCalendarNonBoolPids;
		case ContainerID.EnterpriseResource:
			if (_enterpriseResourceNonBoolPids == null)
			{
				_enterpriseResourceNonBoolPids = FillContainer(Ent_ResourceNonBoolDataRows, _version, provider);
			}
			return _enterpriseResourceNonBoolPids;
		case ContainerID.EnterpriseAssignment:
			if (_enterpriseAssignmentNonBoolPids == null)
			{
				_enterpriseAssignmentNonBoolPids = FillContainer(Ent_AssignmentNonBoolDataRows, _version, provider);
			}
			return _enterpriseAssignmentNonBoolPids;
		case ContainerID.CustomField:
			if (_customfieldNonBoolPids == null)
			{
				_customfieldNonBoolPids = FillContainer(CustomFieldNonBoolDataRows, _version, provider);
			}
			return _customfieldNonBoolPids;
		case ContainerID.LookupTable:
			if (_lookupTableNonBoolPids == null)
			{
				_lookupTableNonBoolPids = FillContainer(LookupTableNonBoolDataRows, _version, provider);
			}
			return _lookupTableNonBoolPids;
		case ContainerID.LookupTableMask:
			if (_lookupTableMaskNonBoolPids == null)
			{
				_lookupTableMaskNonBoolPids = FillContainer(LookupTableMaskNonBoolDataRows, _version, provider);
			}
			return _lookupTableMaskNonBoolPids;
		case ContainerID.LookupTableStructure:
			if (_lookupTableStructNonBoolPids == null)
			{
				_lookupTableStructNonBoolPids = FillContainer(LookupTableStructureNonBoolDataRows, _version, provider);
			}
			return _lookupTableStructNonBoolPids;
		case ContainerID.EditDB:
			if (_editNonBoolPids == null)
			{
				_editNonBoolPids = FillContainer(EditNonBoolDataRows, _version, provider);
			}
			return _editNonBoolPids;
		case ContainerID.Map:
			if (_mapNonBoolPids == null)
			{
				_mapNonBoolPids = FillContainer(MapNonBoolDataRows, _version, provider);
			}
			return _mapNonBoolPids;
		case ContainerID.UDM:
			if (_udmNonBoolPids == null)
			{
				_udmNonBoolPids = FillContainer(UDMNonBoolDataRows, _version, provider);
			}
			return _udmNonBoolPids;
		case ContainerID.VBA:
			if (_vbaNonBoolPids == null)
			{
				_vbaNonBoolPids = FillContainer(VBANonBoolDataRows, _version, provider);
			}
			return _vbaNonBoolPids;
		case ContainerID.Table:
			if (_tableNonBoolPids == null)
			{
				_tableNonBoolPids = FillContainer(TableNonBoolDataRows, _version, provider);
			}
			return _tableNonBoolPids;
		case ContainerID.View:
			if (_viewNonBoolPids == null)
			{
				_viewNonBoolPids = FillContainer(ViewNonBoolDataRows, _version, provider);
			}
			return _viewNonBoolPids;
		case ContainerID.Filter:
			if (_filterNonBoolPids == null)
			{
				_filterNonBoolPids = FillContainer(FilterNonBoolDataRows, _version, provider);
			}
			return _filterNonBoolPids;
		case ContainerID.Report:
			if (_reportNonBoolPids == null)
			{
				_reportNonBoolPids = FillContainer(ReportNonBoolDataRows, _version, provider);
			}
			return _reportNonBoolPids;
		case ContainerID.Group:
			if (_groupNonBoolPids == null)
			{
				_groupNonBoolPids = FillContainer(GroupNonBoolDataRows, _version, provider);
			}
			return _groupNonBoolPids;
		case ContainerID.Commandbar:
			if (_commandBarNonBoolPids == null)
			{
				_commandBarNonBoolPids = FillContainer(CommandBarNonBoolDataRows, _version, provider);
			}
			return _commandBarNonBoolPids;
		case ContainerID.Drawing:
			if (_drawingNonBoolPids == null)
			{
				_drawingNonBoolPids = FillContainer(DrawingNonBoolDataRows, _version, provider);
			}
			return _drawingNonBoolPids;
		case ContainerID.Sprint:
			if (_sprintNonBoolPids == null)
			{
				_sprintNonBoolPids = FillContainer(SprintNonBoolDataRows, _version, provider);
			}
			return _sprintNonBoolPids;
		case ContainerID.BoardColumn:
			if (_boardColumnNonBoolPids == null)
			{
				_boardColumnNonBoolPids = FillContainer(BoardColumnNonBoolDataRows, _version, provider);
			}
			return _boardColumnNonBoolPids;
		default:
			throw new ArgumentException("Cannot get non-bool properties for unknown container " + cntrId, "cntrId");
		}
	}

	public int[] GetFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		switch (cntrId)
		{
		case ContainerID.Calendar:
			if (_calemdarFixedPids == null)
			{
				_calemdarFixedPids = FillContainer(CalendarFixedDataRows, _version, provider);
			}
			return _calemdarFixedPids;
		case ContainerID.Project:
			if (_projectFixedPids == null)
			{
				_projectFixedPids = FillContainer(ProjectFixedDataRows, _version, provider);
			}
			return _projectFixedPids;
		case ContainerID.Resource:
			if (_resourceFixedPids == null)
			{
				_resourceFixedPids = FillContainer(ResourceFixedDataRows, _version, provider);
			}
			return _resourceFixedPids;
		case ContainerID.Task:
			if (_taskFixedPids == null)
			{
				_taskFixedPids = FillContainer(TaskFixedDataRows, _version, provider);
			}
			return _taskFixedPids;
		case ContainerID.Assignment:
			if (_assignmentFixedPids == null)
			{
				_assignmentFixedPids = FillContainer(AssignmentFixedDataRows, _version, provider);
			}
			return _assignmentFixedPids;
		case ContainerID.Link:
			if (_linkFixedPids == null)
			{
				_linkFixedPids = FillContainer(LinkFixedDataRows, _version, provider);
			}
			return _linkFixedPids;
		case ContainerID.EnterpriseCalendar:
			if (_enterpriseCalendarFixedPids == null)
			{
				_enterpriseCalendarFixedPids = FillContainer(Ent_CalendarFixedDataRows, _version, provider);
			}
			return _enterpriseCalendarFixedPids;
		case ContainerID.EnterpriseResource:
			if (_enterpriseResourceFixedPids == null)
			{
				_enterpriseResourceFixedPids = FillContainer(Ent_ResourceFixedDataRows, _version, provider);
			}
			return _enterpriseResourceFixedPids;
		case ContainerID.EnterpriseAssignment:
			if (_enterpriseAssignmentFixedPids == null)
			{
				_enterpriseAssignmentFixedPids = FillContainer(Ent_AssignmentFixedDataRows, _version, provider);
			}
			return _enterpriseAssignmentFixedPids;
		case ContainerID.EditDB:
			if (_editFixedPids == null)
			{
				_editFixedPids = FillContainer(EditDBFixedDataRows, _version, provider);
			}
			return _editFixedPids;
		case ContainerID.Map:
			if (_mapFixedPids == null)
			{
				_mapFixedPids = FillContainer(MapFixedDataRows, _version, provider);
			}
			return _mapFixedPids;
		case ContainerID.UDM:
			if (_udmFixedPids == null)
			{
				_udmFixedPids = FillContainer(UDMFixedDataRows, _version, provider);
			}
			return _udmFixedPids;
		case ContainerID.VBA:
			if (_vbaFixedPids == null)
			{
				_vbaFixedPids = FillContainer(VBAFixedDataRows, _version, provider);
			}
			return _vbaFixedPids;
		case ContainerID.Table:
			if (_tableFixedPids == null)
			{
				_tableFixedPids = FillContainer(TableFixedDataRows, _version, provider);
			}
			return _tableFixedPids;
		case ContainerID.View:
			if (_viewFixedPids == null)
			{
				_viewFixedPids = FillContainer(ViewFixedDataRows, _version, provider);
			}
			return _viewFixedPids;
		case ContainerID.Filter:
			if (_filterFixedPids == null)
			{
				_filterFixedPids = FillContainer(FilterFixedDataRows, _version, provider);
			}
			return _filterFixedPids;
		case ContainerID.Report:
			if (_reportFixedPids == null)
			{
				_reportFixedPids = FillContainer(ReportFixedDataRows, _version, provider);
			}
			return _reportFixedPids;
		case ContainerID.Group:
			if (_groupFixedPids == null)
			{
				_groupFixedPids = FillContainer(GroupFixedDataRows, _version, provider);
			}
			return _groupFixedPids;
		case ContainerID.Commandbar:
			if (_commandBarFixedPids == null)
			{
				_commandBarFixedPids = FillContainer(CommandBarFixedDataRows, _version, provider);
			}
			return _commandBarFixedPids;
		case ContainerID.CustomField:
			if (_customFieldFixedPids == null)
			{
				_customFieldFixedPids = FillContainer(CustomFieldFixedDataRows, _version, provider);
			}
			return _customFieldFixedPids;
		case ContainerID.LookupTable:
			if (_lookupTableFixedPids == null)
			{
				_lookupTableFixedPids = FillContainer(LookupTableFixedDataRows, _version, provider);
			}
			return _lookupTableFixedPids;
		case ContainerID.LookupTableMask:
			if (_lookupTableMaskFixedPids == null)
			{
				_lookupTableMaskFixedPids = FillContainer(LookupTableMaskFixedDataRows, _version, provider);
			}
			return _lookupTableMaskFixedPids;
		case ContainerID.LookupTableStructure:
			if (_lookupTableStructFixedPids == null)
			{
				_lookupTableStructFixedPids = FillContainer(LookupTableStructureFixedDataRows, _version, provider);
			}
			return _lookupTableStructFixedPids;
		case ContainerID.Drawing:
			if (_drawingFixedPids == null)
			{
				_drawingFixedPids = FillContainer(DrawingFixedDataRows, _version, provider);
			}
			return _drawingFixedPids;
		case ContainerID.Sprint:
			if (_sprintFixedPids == null)
			{
				_sprintFixedPids = FillContainer(SprintFixedDataRows, _version, provider);
			}
			return _sprintFixedPids;
		case ContainerID.BoardColumn:
			if (_boardColumnFixedPids == null)
			{
				_boardColumnFixedPids = FillContainer(BoardColumnFixedDataRows, _version, provider);
			}
			return _boardColumnFixedPids;
		default:
			throw new ArgumentException("Cannot get fixed properties for unknown container " + cntrId, "cntrId");
		}
	}

	public int[] GetCustomRowFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Project => Project_CustomRow_Fixed_PIDs, 
			ContainerID.Resource => Resource_CustomRow_Fixed_PIDs, 
			ContainerID.EnterpriseResource => Ent_Resource_CustomRow_Fixed_PIDs, 
			ContainerID.Task => Task_CustomRow_Fixed_PIDs, 
			ContainerID.Assignment => Assignment_CustomRow_Fixed_PIDs, 
			_ => throw new ArgumentException("Cannot get custom row fixed properties for container " + cntrId, "cntrId"), 
		};
	}

	public int[] GetSaveOnlyPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		switch (cntrId)
		{
		case ContainerID.Calendar:
		case ContainerID.Project:
		case ContainerID.Task:
		case ContainerID.Resource:
		case ContainerID.Assignment:
		case ContainerID.Link:
		case ContainerID.LookupTableStructure:
		case ContainerID.EditDB:
		case ContainerID.Map:
		case ContainerID.UDM:
		case ContainerID.VBA:
		case ContainerID.Table:
		case ContainerID.View:
		case ContainerID.Filter:
		case ContainerID.Report:
		case ContainerID.Group:
		case ContainerID.Commandbar:
		case ContainerID.EnterpriseCalendar:
		case ContainerID.EnterpriseResource:
		case ContainerID.EnterpriseAssignment:
		case ContainerID.CustomField:
		case ContainerID.LookupTable:
		case ContainerID.LookupTableMask:
		case ContainerID.Drawing:
		case ContainerID.Sprint:
		case ContainerID.BoardColumn:
			return EmptyArrayOfPids;
		default:
			throw new ArgumentException("Cannot get SaveOnly properties for unknown container " + cntrId, "cntrId");
		}
	}

	public bool IsLoadOnlyProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid)
	{
		switch (cntrId)
		{
		case ContainerID.Assignment:
			switch (pid)
			{
			case 205521636:
			case 255853210:
			case 255853212:
				return true;
			default:
				return false;
			}
		case ContainerID.CustomField:
			switch (pid)
			{
			case 87:
			case 89:
			case 90:
				return true;
			default:
				return false;
			}
		case ContainerID.Project:
			if (pid == 37748833 || pid == 37753795)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	private static Property CreateBaselinePrototypeProperty(Property baselineProperty)
	{
		string databaseColumnName = baselineProperty.DatabaseColumnName;
		databaseColumnName = databaseColumnName.Substring(0, databaseColumnName.LastIndexOf("_"));
		return new Property(baselineProperty.Type, baselineProperty.WinprojPid, baselineProperty.DatabasePropertyIdentifier, databaseColumnName, baselineProperty.Size, baselineProperty.VarEnum, baselineProperty.TableName, baselineProperty.Classification, isFixedLength: false, mayDefer: false);
	}

	public int[] GetBaselineFixedPropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Resource => Resource_Baseline_Fixed_PIDs, 
			ContainerID.Task => Task_Baseline_Fixed_PIDs, 
			ContainerID.Assignment => Assignment_Baseline_Fixed_PIDs, 
			_ => throw new ArgumentException("Cannot get baseline fixed properties for container " + cntrId, "cntrId"), 
		};
	}

	private static int[] InitializeTaskBaselineProperties()
	{
		int[] array = new int[Task_Baseline_Start_PIDs.Length + Task_Baseline_Finish_PIDs.Length + Task_Baseline_Work_PIDs.Length + Task_Baseline_Cost_PIDs.Length + Task_Baseline_Fixed_Cost_PIDs.Length + Task_Baseline_Fixed_Cost_Accrual_PIDs.Length + Task_Baseline_Commitment_Start_PIDs.Length + Task_Baseline_Commitment_Finish_PIDs.Length + Task_Baseline_Budget_Work_PIDs.Length + Task_Baseline_Budget_Cost_PIDs.Length + Task_Baseline_Duration_PIDs.Length + Task_Baseline_Duration_Format_PIDs.Length + Task_Baseline_Contour_Data_PIDs.Length + Task_Baseline_Freeform_Duration_PIDs.Length + Task_Baseline_Freeform_Start_Date_PIDs.Length + Task_Baseline_Freeform_Finish_Date_PIDs.Length];
		int origIdx = 0;
		origIdx = AppendArrayToArray(Task_Baseline_Start_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Finish_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Work_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Cost_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Fixed_Cost_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Fixed_Cost_Accrual_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Commitment_Start_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Commitment_Finish_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Budget_Work_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Budget_Cost_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Duration_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Duration_Format_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Contour_Data_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Freeform_Duration_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Freeform_Start_Date_PIDs, array, origIdx);
		origIdx = AppendArrayToArray(Task_Baseline_Freeform_Finish_Date_PIDs, array, origIdx);
		Array.Sort(array);
		return array;
	}

	private static int AppendArrayToArray(int[] src, int[] dest, int origIdx)
	{
		src.CopyTo(dest, origIdx);
		return origIdx + src.Length;
	}

	private static Dictionary<int, Property> InitializeTaskBaselinePropertyPrototypes()
	{
		Dictionary<int, Property> dictionary = new Dictionary<int, Property>(Task_Baseline_PIDs.Length);
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Start_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743723)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Finish_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743724)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743686)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Fixed_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744160)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Fixed_Cost_Accrual_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744853)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Commitment_Start_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744854)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Commitment_Finish_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744855)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Budget_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744856)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Budget_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744857)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743681)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Duration_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743707)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Duration_Format_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188743859)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Contour_Data_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744834)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Freeform_Start_Date_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744979)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Freeform_Duration_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744981)));
		AddBaselinePropertyPrototypes(dictionary, Task_Baseline_Freeform_Finish_Date_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.TaskEntity.GetProperty(188744980)));
		return dictionary;
	}

	private static Dictionary<int, short> InitializeTaskBaselineNumbers()
	{
		Dictionary<int, short> dictionary = new Dictionary<int, short>(Task_Baseline_PIDs.Length);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Start_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Finish_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Fixed_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Fixed_Cost_Accrual_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Commitment_Start_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Commitment_Finish_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Budget_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Budget_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Duration_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Duration_Format_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Contour_Data_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Freeform_Start_Date_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Freeform_Finish_Date_PIDs);
		AddBaselinePropertyNumber(dictionary, Task_Baseline_Freeform_Duration_PIDs);
		return dictionary;
	}

	private static int[] GetTaskBaselineProperties(short baselineNum)
	{
		return new int[16]
		{
			Task_Baseline_Start_PIDs[baselineNum],
			Task_Baseline_Finish_PIDs[baselineNum],
			Task_Baseline_Cost_PIDs[baselineNum],
			Task_Baseline_Fixed_Cost_PIDs[baselineNum],
			Task_Baseline_Fixed_Cost_Accrual_PIDs[baselineNum],
			Task_Baseline_Commitment_Start_PIDs[baselineNum],
			Task_Baseline_Commitment_Finish_PIDs[baselineNum],
			Task_Baseline_Budget_Work_PIDs[baselineNum],
			Task_Baseline_Budget_Cost_PIDs[baselineNum],
			Task_Baseline_Work_PIDs[baselineNum],
			Task_Baseline_Duration_PIDs[baselineNum],
			Task_Baseline_Duration_Format_PIDs[baselineNum],
			Task_Baseline_Contour_Data_PIDs[baselineNum],
			Task_Baseline_Freeform_Start_Date_PIDs[baselineNum],
			Task_Baseline_Freeform_Finish_Date_PIDs[baselineNum],
			Task_Baseline_Freeform_Duration_PIDs[baselineNum]
		};
	}

	private static int[] InitializeResourceBaselineProperties()
	{
		int[] array = new int[Resource_Baseline_Work_PIDs.Length + Resource_Baseline_Cost_PIDs.Length + Resource_Baseline_Budget_Work_PIDs.Length + Resource_Baseline_Budget_Cost_PIDs.Length + Resource_Baseline_Contour_Data_PIDs.Length];
		int num = 0;
		Resource_Baseline_Work_PIDs.CopyTo(array, num);
		num += Resource_Baseline_Work_PIDs.Length;
		Resource_Baseline_Cost_PIDs.CopyTo(array, num);
		num += Resource_Baseline_Cost_PIDs.Length;
		Resource_Baseline_Budget_Work_PIDs.CopyTo(array, num);
		num += Resource_Baseline_Budget_Work_PIDs.Length;
		Resource_Baseline_Budget_Cost_PIDs.CopyTo(array, num);
		num += Resource_Baseline_Budget_Cost_PIDs.Length;
		Resource_Baseline_Contour_Data_PIDs.CopyTo(array, num);
		num += Resource_Baseline_Contour_Data_PIDs.Length;
		Array.Sort(array);
		return array;
	}

	private static Dictionary<int, Property> InitializeResourceBaselinePropertyPrototypes()
	{
		Dictionary<int, Property> dictionary = new Dictionary<int, Property>(Resource_Baseline_PIDs.Length);
		AddBaselinePropertyPrototypes(dictionary, Resource_Baseline_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.ResourceEntity.GetProperty(205520913)));
		AddBaselinePropertyPrototypes(dictionary, Resource_Baseline_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.ResourceEntity.GetProperty(205520911)));
		AddBaselinePropertyPrototypes(dictionary, Resource_Baseline_Budget_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.ResourceEntity.GetProperty(205521652)));
		AddBaselinePropertyPrototypes(dictionary, Resource_Baseline_Budget_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.ResourceEntity.GetProperty(205521653)));
		AddBaselinePropertyPrototypes(dictionary, Resource_Baseline_Contour_Data_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.ResourceEntity.GetProperty(205521637)));
		return dictionary;
	}

	private static Dictionary<int, short> InitializeResourceBaselineNumbers()
	{
		Dictionary<int, short> dictionary = new Dictionary<int, short>(Resource_Baseline_PIDs.Length);
		AddBaselinePropertyNumber(dictionary, Resource_Baseline_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Resource_Baseline_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Resource_Baseline_Budget_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Resource_Baseline_Budget_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Resource_Baseline_Contour_Data_PIDs);
		return dictionary;
	}

	private static int[] GetResourceBaselineProperties(short baselineNum)
	{
		return new int[5]
		{
			Resource_Baseline_Cost_PIDs[baselineNum],
			Resource_Baseline_Work_PIDs[baselineNum],
			Resource_Baseline_Budget_Work_PIDs[baselineNum],
			Resource_Baseline_Budget_Cost_PIDs[baselineNum],
			Resource_Baseline_Contour_Data_PIDs[baselineNum]
		};
	}

	private static int[] InitializeAssigmentBaselineProperties()
	{
		int[] array = new int[Assignment_Baseline_Start_PIDs.Length + Assignment_Baseline_Finish_PIDs.Length + Assignment_Baseline_Work_PIDs.Length + Assignment_Baseline_Cost_PIDs.Length + Assignment_Baseline_Cost_Per_Use_PIDs.Length + Assignment_Baseline_Budget_Work_PIDs.Length + Assignment_Baseline_Budget_Cost_PIDs.Length + Assignment_Baseline_Contour_Data_PIDs.Length];
		int num = 0;
		Assignment_Baseline_Start_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Start_PIDs.Length;
		Assignment_Baseline_Finish_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Finish_PIDs.Length;
		Assignment_Baseline_Work_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Work_PIDs.Length;
		Assignment_Baseline_Cost_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Cost_PIDs.Length;
		Assignment_Baseline_Cost_Per_Use_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Cost_Per_Use_PIDs.Length;
		Assignment_Baseline_Budget_Work_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Budget_Work_PIDs.Length;
		Assignment_Baseline_Budget_Cost_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Budget_Cost_PIDs.Length;
		Assignment_Baseline_Contour_Data_PIDs.CopyTo(array, num);
		num += Assignment_Baseline_Contour_Data_PIDs.Length;
		Array.Sort(array);
		return array;
	}

	private static Dictionary<int, Property> InitializeAssignmentBaselinePropertyPrototypes()
	{
		Dictionary<int, Property> dictionary = new Dictionary<int, Property>(Assignment_Baseline_PIDs.Length);
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Start_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255852690)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Finish_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255852691)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255852576)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255852560)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Cost_Per_Use_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255852811)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Budget_Work_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255853217)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Budget_Cost_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255853218)));
		AddBaselinePropertyPrototypes(dictionary, Assignment_Baseline_Contour_Data_PIDs, CreateBaselinePrototypeProperty(EntityCollection.Entities.AssignmentEntity.GetProperty(255853197)));
		return dictionary;
	}

	private static Dictionary<int, short> InitializeAssignmentBaselineNumbers()
	{
		Dictionary<int, short> dictionary = new Dictionary<int, short>(Assignment_Baseline_PIDs.Length);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Start_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Finish_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Cost_Per_Use_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Budget_Work_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Budget_Cost_PIDs);
		AddBaselinePropertyNumber(dictionary, Assignment_Baseline_Contour_Data_PIDs);
		return dictionary;
	}

	private static int[] GetAssignmentBaselineProperties(short baselineNum)
	{
		return new int[8]
		{
			Assignment_Baseline_Start_PIDs[baselineNum],
			Assignment_Baseline_Finish_PIDs[baselineNum],
			Assignment_Baseline_Cost_PIDs[baselineNum],
			Assignment_Baseline_Work_PIDs[baselineNum],
			Assignment_Baseline_Cost_Per_Use_PIDs[baselineNum],
			Assignment_Baseline_Budget_Work_PIDs[baselineNum],
			Assignment_Baseline_Budget_Cost_PIDs[baselineNum],
			Assignment_Baseline_Contour_Data_PIDs[baselineNum]
		};
	}

	public int[] GetBaselinePropertiesForContainer(IProjectServerSqlSessionProvider provider, ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Resource => Resource_Baseline_PIDs, 
			ContainerID.Task => Task_Baseline_PIDs, 
			ContainerID.Assignment => Assignment_Baseline_PIDs, 
			_ => EmptyArrayOfPids, 
		};
	}

	public Property GetPrototypeBaselineProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid)
	{
		return cntrId switch
		{
			ContainerID.Resource => ResourceBaselinePropertyPrototypes[pid], 
			ContainerID.Task => TaskBaselinePropertyPrototypes[pid], 
			ContainerID.Assignment => AssignmentBaselinePropertyPrototypes[pid], 
			_ => throw new ArgumentException("Cannot get baseline properties for container " + cntrId, "cntrId"), 
		};
	}

	public bool IsBaselineProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid)
	{
		return cntrId switch
		{
			ContainerID.Resource => ResourceBaselinePropertyPrototypes.ContainsKey(pid), 
			ContainerID.Task => TaskBaselinePropertyPrototypes.ContainsKey(pid), 
			ContainerID.Assignment => AssignmentBaselinePropertyPrototypes.ContainsKey(pid), 
			_ => false, 
		};
	}

	public bool IsBaselineProperty(IProjectServerSqlSessionProvider provider, int pid)
	{
		return BaselinePropertyPidsToSqlNames.ContainsKey(pid);
	}

	public short GetBaselineNumber(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid)
	{
		return cntrId switch
		{
			ContainerID.Resource => ResourceBaselineNumbers[pid], 
			ContainerID.Task => TaskBaselineNumbers[pid], 
			ContainerID.Assignment => AssignmentBaselineNumbers[pid], 
			_ => throw new ArgumentException("Cannot get baseline properties for container " + cntrId, "cntrId"), 
		};
	}

	public int[] GetBaselineProperties(IProjectServerSqlSessionProvider provider, ContainerID cntrId, short baselineNum)
	{
		return cntrId switch
		{
			ContainerID.Resource => GetResourceBaselineProperties(baselineNum), 
			ContainerID.Task => GetTaskBaselineProperties(baselineNum), 
			ContainerID.Assignment => GetAssignmentBaselineProperties(baselineNum), 
			_ => throw new ArgumentException("Cannot get baseline properties for container " + cntrId, "cntrId"), 
		};
	}

	private static void AddBaselinePropertyPrototypes(Dictionary<int, Property> prototypes, int[] pids, Property proto)
	{
		foreach (int key in pids)
		{
			prototypes.Add(key, proto);
		}
	}

	private static void AddBaselinePropertyNumber(Dictionary<int, short> baselineNumbers, int[] pids)
	{
		for (short num = 0; num < pids.Length; num++)
		{
			baselineNumbers.Add(pids[num], num);
		}
	}

	private static Dictionary<int, string> InitializeBaselinePropertyPidsToSqlNames(Dictionary<string, int> sqlNamesToPidsMapping)
	{
		return BaselinePropertySqlNamesToPids.Keys.ToDictionary((string sqlName) => sqlNamesToPidsMapping[sqlName], ignoreMultipleEntries: false);
	}

	private static Dictionary<string, int> InitializeBaselinePropertySqlNamesToPids()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Start_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Finish_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Fixed_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Fixed_Cost_Accrual_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Commitment_Start_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Commitment_Finish_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Budget_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Budget_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Duration_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Duration_Format_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Contour_Data_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Freeform_Start_Date_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Freeform_Finish_Date_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.TaskEntity, Task_Baseline_Freeform_Duration_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.ResourceEntity, Resource_Baseline_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.ResourceEntity, Resource_Baseline_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.ResourceEntity, Resource_Baseline_Budget_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.ResourceEntity, Resource_Baseline_Budget_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.ResourceEntity, Resource_Baseline_Contour_Data_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Start_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Finish_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Cost_Per_Use_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Budget_Work_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Budget_Cost_PIDs);
		AddToPropertySqlNamesToPids(dictionary, EntityCollection.Entities.AssignmentEntity, Assignment_Baseline_Contour_Data_PIDs);
		return dictionary;
	}

	private static void AddToPropertySqlNamesToPids(Dictionary<string, int> baselinePropertySqlNamesToPids, Entity entity, int[] pids)
	{
		for (int i = 0; i < pids.Length; i++)
		{
			Property property = entity.GetProperty(pids[i]);
			if (property == null)
			{
				throw new ArgumentException("Invalid metadata for baseline property!");
			}
			baselinePropertySqlNamesToPids.Add(property.DatabaseColumnName, pids[i]);
		}
	}

	public string GetBaselinePropertySqlName(IProjectServerSqlSessionProvider provider, int pid)
	{
		BaselinePropertyPidsToSqlNames.TryGetValue(pid, out var value);
		return value;
	}

	public int GetBaselinePropertyPid(IProjectServerSqlSessionProvider provider, string sqlName)
	{
		int value = -1;
		if (!string.IsNullOrEmpty(sqlName) && BaselinePropertySqlNamesToPids.TryGetValue(sqlName, out value))
		{
			return value;
		}
		return -1;
	}

	public static int ConvertBaselineFreeformPidToScheduled(int pid)
	{
		int num = Array.IndexOf(Task_Baseline_Freeform_Duration_PIDs, pid);
		if (num != -1)
		{
			return Task_Baseline_Duration_PIDs[num];
		}
		num = Array.IndexOf(Task_Baseline_Freeform_Start_Date_PIDs, pid);
		if (num != -1)
		{
			return Task_Baseline_Start_PIDs[num];
		}
		num = Array.IndexOf(Task_Baseline_Freeform_Finish_Date_PIDs, pid);
		if (num != -1)
		{
			return Task_Baseline_Finish_PIDs[num];
		}
		return -1;
	}

	public static int ConvertBaselineScheduledPidToFreeform(int pid)
	{
		int num = Array.FindIndex(Task_Baseline_Duration_PIDs, (int t) => t == pid);
		if (num != -1)
		{
			return Task_Baseline_Freeform_Duration_PIDs[num];
		}
		num = Array.FindIndex(Task_Baseline_Start_PIDs, (int t) => t == pid);
		if (num != -1)
		{
			return Task_Baseline_Freeform_Start_Date_PIDs[num];
		}
		num = Array.FindIndex(Task_Baseline_Finish_PIDs, (int t) => t == pid);
		if (num != -1)
		{
			return Task_Baseline_Freeform_Finish_Date_PIDs[num];
		}
		return -1;
	}

	internal static bool IsFreeformBaselineProperty(int fieldId)
	{
		return ConvertBaselineFreeformPidToScheduled(fieldId) != -1;
	}

	internal static bool IsScheduledBaselineProperty(int fieldId)
	{
		return ConvertBaselineScheduledPidToFreeform(fieldId) != -1;
	}

	private void InitializeBaselineScheduledPidsToEstimate(IProjectServerSqlSessionProvider provider)
	{
		_baselineScheduledPidsToEstimate = new Dictionary<string, string>();
		Action<int> fn = delegate(int t)
		{
			string baselinePropertySqlName = GetBaselinePropertySqlName(provider, t);
			string value = baselinePropertySqlName.Replace("TB_BASE_", "TB_BASE_EST_");
			_baselineScheduledPidsToEstimate.Add(baselinePropertySqlName, value);
		};
		Task_Baseline_Duration_PIDs.Apply(fn);
		Task_Baseline_Start_PIDs.Apply(fn);
		Task_Baseline_Finish_PIDs.Apply(fn);
	}

	private void InitializeBaselineEstimatePidsToScheduled()
	{
		_baselineEstimatePidsToScheduled = BaselineScheduledPidsToEstimate.ToDictionary((KeyValuePair<string, string> t) => t.Value, (KeyValuePair<string, string> t) => t.Key, ignoreMultipleEntries: false);
	}

	public bool IsBaselineScheduledPidWithEstimateCounterpart(IProjectServerSqlSessionProvider provider, int pid)
	{
		string baselinePropertySqlName = GetBaselinePropertySqlName(provider, pid);
		if (baselinePropertySqlName != null)
		{
			return BaselineScheduledPidsToEstimate.ContainsKey(baselinePropertySqlName);
		}
		return false;
	}

	public string GetBaselineEstimateFromScheduledField(IProjectServerSqlSessionProvider provider, string fieldName)
	{
		BaselineScheduledPidsToEstimate.TryGetValue(fieldName, out var value);
		return value;
	}

	public string GetBaselineScheduledFromEstimateField(IProjectServerSqlSessionProvider provider, string fieldName)
	{
		BaselineEstimatePidsToScheduled.TryGetValue(fieldName, out var value);
		return value;
	}

	private static void AddToValidPids(HashSet<int> validPids, int[] pids, ContainerID cntrId)
	{
		if (pids != null && pids.Length > 0)
		{
			for (int i = 0; i < pids.Length; i++)
			{
				ULS.SendTraceTag(6326146u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "Adding property {0} for container {1}", pids[i], cntrId.ToString());
				validPids.Add(pids[i]);
			}
		}
	}

	private void InitializeValidProperties(IProjectServerSqlSessionProvider provider)
	{
		if (Valid_PIDs != null)
		{
			return;
		}
		Dictionary<ContainerID, HashSet<int>> dictionary = new Dictionary<ContainerID, HashSet<int>>();
		foreach (ContainerID value in Enum.GetValues(typeof(ContainerID)))
		{
			HashSet<int> hashSet = new HashSet<int>();
			ULS.SendTraceTag(6326147u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "Adding fixed properties for container {0}", value.ToString());
			AddToValidPids(hashSet, GetFixedPropertiesForContainer(provider, value), value);
			ULS.SendTraceTag(6326148u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "Adding boolean properties for container {0}", value.ToString());
			AddToValidPids(hashSet, GetBooleanPropertiesForContainer(provider, value), value);
			ULS.SendTraceTag(6326149u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "Adding non-boolean properties for container {0}", value.ToString());
			AddToValidPids(hashSet, GetNonBooleanPropertiesForContainer(provider, value), value);
			ULS.SendTraceTag(6326150u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "Adding baseline properties for container {0}", value.ToString());
			AddToValidPids(hashSet, GetBaselinePropertiesForContainer(provider, value), value);
			dictionary[value] = hashSet;
		}
		Valid_PIDs = dictionary;
	}

	public bool IsValidProperty(IProjectServerSqlSessionProvider provider, ContainerID cntrId, int pid)
	{
		InitializeValidProperties(provider);
		return Valid_PIDs[cntrId].Contains(pid);
	}
}
