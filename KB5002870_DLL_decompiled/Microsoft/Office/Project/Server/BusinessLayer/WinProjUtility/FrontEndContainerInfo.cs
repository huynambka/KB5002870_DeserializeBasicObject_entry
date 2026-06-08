using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class FrontEndContainerInfo : ContainerInfo
{
	private readonly int _pidMask;

	private readonly int _guidPid;

	private readonly int _namePid;

	private readonly int _binDataPid;

	private readonly int _drawingOfficeArtPid;

	private readonly WinProjProperty _guidProperty;

	private readonly WinProjProperty _enityTypeProperty;

	private readonly WinProjProperty _nameProperty;

	private readonly WinProjProperty _binDataProperty;

	private readonly WinProjProperty _drawingOfficeArtDataProperty;

	internal override int PIDMask => _pidMask;

	internal override int GuidPid => _guidPid;

	internal override string GuidColName => "PFE_UID";

	internal int NamePid => _namePid;

	internal int BinDataPid => _binDataPid;

	internal int EntityTypePid => 0;

	internal override Property GetProperty(int pid)
	{
		if (_guidPid == pid)
		{
			return _guidProperty;
		}
		if (_namePid == pid)
		{
			return _nameProperty;
		}
		if (_binDataPid == pid)
		{
			return _binDataProperty;
		}
		if (pid == 0)
		{
			return _enityTypeProperty;
		}
		if (_drawingOfficeArtPid == pid)
		{
			return _drawingOfficeArtDataProperty;
		}
		throw new Exception("Unknown property : " + pid);
	}

	internal override bool IsCompressedProperty(int pid)
	{
		return _binDataPid == pid;
	}

	internal FrontEndContainerInfo(ContainerID containerID, int pidMask, int guidPid, Guid entityTypeGuid, IPlatformContext context)
		: base(containerID, entityTypeGuid, context)
	{
		_pidMask = pidMask;
		_guidPid = guidPid;
		_namePid = _pidMask | 2;
		_binDataPid = _pidMask | 0x13C4;
		_drawingOfficeArtPid = _pidMask | 0xA;
		_guidProperty = new WinProjProperty(PropertyType.GuidEng96, _guidPid, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "PFE_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: true, mayDefer: false);
		_enityTypeProperty = new WinProjProperty(PropertyType.GuidEng96, 0, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "MD_ENT_TYPE_UID", 16, VarEnum.VT_CLSID, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: true, mayDefer: false);
		_nameProperty = new WinProjProperty(PropertyType.StringEng96, _namePid, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "PFE_OBJECT_NAME", 512, VarEnum.VT_BSTR, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: false, mayDefer: true);
		_binDataProperty = new WinProjProperty(PropertyType.InvalidEng96, _binDataPid, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "PFE_OBJECT_DATA", 16, VarEnum.VT_USERDEFINED, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: false, mayDefer: true);
		_drawingOfficeArtDataProperty = new WinProjProperty(PropertyType.StringEng96, _drawingOfficeArtPid, PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture), "PFE_PROPERTIES", 65532, VarEnum.VT_BSTR, "MSP_PROJECT_FRONT_END", Classification.Core, isFixedLength: false, mayDefer: true);
	}
}
