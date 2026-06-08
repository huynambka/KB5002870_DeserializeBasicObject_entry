using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

internal abstract class ResourcePlanWorkTranslatorDispatcher
{
	internal class ScaleCapacityToWorkUnitsCapacityProvider : CapacityProviderWithScaling
	{
		internal ScaleCapacityToWorkUnitsCapacityProvider(IResourceCapacityProvider capacityProvider)
			: base(capacityProvider, 0.0001)
		{
		}
	}

	private SvrDoc _doc;

	private bool _isFTE;

	private decimal _fteSetting;

	private Lazy<long> _defaultCapacityPerDay;

	private ITimephasedWorkUnitTranslator _nonFTETranslator;

	private ITimephasedWorkUnitTranslator _userDefinedFTETranslator;

	private IDictionary<Guid, ITimephasedWorkUnitTranslator> _fteTranslatorsByResUid;

	internal ResourcePlanWorkTranslatorDispatcher(IPlatformContext context, SvrDoc doc, bool isFTE)
	{
		_doc = doc;
		Func<long> valueFactory = () => _doc.GetCalCntr().GetDefaultCapacityPerDay();
		_defaultCapacityPerDay = new Lazy<long>(valueFactory);
		_isFTE = isFTE;
		if (isFTE)
		{
			DAL.StoreDal storeDal = new DAL.StoreDal(context.Dal, DataStoreEnum.PublishedStore);
			_fteSetting = storeDal.ResourcePlan.GetServerResPlanFTESetting();
			if (_fteSetting < 0m)
			{
				_fteTranslatorsByResUid = new Dictionary<Guid, ITimephasedWorkUnitTranslator>();
			}
		}
	}

	protected abstract ITimephasedWorkUnitTranslator GetTranslatorForFTE(IFTEConverter converter);

	protected abstract ITimephasedWorkUnitTranslator GetTranslatorForNonFTE();

	internal ITimephasedWorkUnitTranslator GetWorkTranslator(Guid resourceUid)
	{
		if (_isFTE)
		{
			if (_fteSetting < 0m)
			{
				if (!_fteTranslatorsByResUid.TryGetValue(resourceUid, out var value))
				{
					IFTEConverter fteConverter = GetFteConverter(resourceUid);
					value = GetTranslatorForFTE(fteConverter);
					_fteTranslatorsByResUid[resourceUid] = value;
				}
				return value;
			}
			if (_userDefinedFTETranslator == null)
			{
				IFTEConverter fteConverter2 = GetFteConverter(Guid.Empty);
				_userDefinedFTETranslator = GetTranslatorForFTE(fteConverter2);
			}
			return _userDefinedFTETranslator;
		}
		if (_nonFTETranslator == null)
		{
			_nonFTETranslator = GetTranslatorForNonFTE();
		}
		return _nonFTETranslator;
	}

	private IFTEConverter GetFteConverter(Guid resUid)
	{
		if (_fteSetting >= 0m)
		{
			long num = (long)_fteSetting * 10000;
			if (num < 0 || num > 144000000)
			{
				throw new ArgumentException("The value of resource plan hours per day must be from 0h through 24h.");
			}
			StandardCalendarBasedCapacityProvider standardCalendarBasedCapacityProvider = new StandardCalendarBasedCapacityProvider(_doc.GetCalCntr().StandardCalendar, num);
			AbsoluteDaysBasedCapacityProvider absoluteDaysBasedCapacityProvider = new AbsoluteDaysBasedCapacityProvider(num);
			CompoundResourceCapacityProvider capacityProvider = new CompoundResourceCapacityProvider(standardCalendarBasedCapacityProvider, absoluteDaysBasedCapacityProvider);
			ScaleCapacityToWorkUnitsCapacityProvider capacityProvider2 = new ScaleCapacityToWorkUnitsCapacityProvider(capacityProvider);
			return new FTEConverter(capacityProvider2);
		}
		ResourceCalendarBasedCapacityProvider resourceCalendarBasedCapacityProvider = new ResourceCalendarBasedCapacityProvider(_doc, resUid);
		AbsoluteDaysBasedCapacityProvider absoluteDaysBasedCapacityProvider2 = new AbsoluteDaysBasedCapacityProvider(_defaultCapacityPerDay.Value);
		CompoundResourceCapacityProvider capacityProvider3 = new CompoundResourceCapacityProvider(resourceCalendarBasedCapacityProvider, absoluteDaysBasedCapacityProvider2);
		ScaleCapacityToWorkUnitsCapacityProvider capacityProvider4 = new ScaleCapacityToWorkUnitsCapacityProvider(capacityProvider3);
		return new FTEConverter(capacityProvider4);
	}
}
