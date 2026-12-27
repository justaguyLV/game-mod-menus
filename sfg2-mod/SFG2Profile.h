#pragma once

// IProfile.h and Memory/IMemory.h are already included by main_android.cpp
// before this file, same as PUBG.h -- no includes needed here.

// Second pass GWorld hunt: the first pass (checking the vtable pointer
// against the WHOLE module range) returned 997 "plausible" hits -- the
// module range is huge (tens of MB) so random bit patterns land inside it
// by chance far too often. Tightened to the actual vtable-storage section
// (.data.rel.ro, where C++ vtables for classes like ULevel really live),
// which is a much narrower, much more specific range.
class SFG2Profile : public IProfile
{
public:
	SFG2Profile() = default;

	std::vector<std::string> GetSupportedGames() const override
	{
		return {
		    "com.ForgeGames.SpecialForcesGroup2",
		};
	}

	uintptr_t GetGObjects() const override
	{
		const uintptr_t Base = MD7::Globals::GMemory->GetUnrealModule().GetBase();
		if (!Base)
			return 0;

		// .data.rel.ro: rva 0x4117020, size 0x57ed80 (from readelf on this binary).
		const uintptr_t VTableRangeStart = Base + 0x4117020;
		const uintptr_t VTableRangeEnd   = VTableRangeStart + 0x57ed80;

		struct Range { uintptr_t start; uintptr_t size; const char* name; };
		static const Range Ranges[] = {
		    {0x46a0000, 0x197c0, "data"},
		    {0x46b97c0, 0x2e59a0, "bss"},
		};

		int found = 0;
		int checked = 0;
		for (const auto& R : Ranges)
		{
			for (uintptr_t off = 0; off + 8 <= R.size; off += 8)
			{
				const uintptr_t SlotAddr = Base + R.start + off;
				checked++;

				const uintptr_t Candidate = MD7::Globals::GMemory->Read<uintptr_t>(SlotAddr);
				if (Candidate == 0)
					continue;
				if (!MD7::Globals::GMemory->IsAddressReadable(Candidate))
					continue;

				const uintptr_t PersistentLevel = MD7::Globals::GMemory->Read<uintptr_t>(Candidate + 0x20);
				if (PersistentLevel == 0)
					continue;
				if (!MD7::Globals::GMemory->IsAddressReadable(PersistentLevel))
					continue;

				const uintptr_t LevelVTable = MD7::Globals::GMemory->Read<uintptr_t>(PersistentLevel);
				const bool bVTableInRange = LevelVTable >= VTableRangeStart && LevelVTable < VTableRangeEnd;

				if (bVTableInRange)
				{
					found++;
					MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
					    "SFG2GWORLD2 region={} rva={:#x} slot={:#x} candidate={:#x} persistentLevel={:#x} levelVTable={:#x}\n",
					    R.name, (R.start + off), SlotAddr, Candidate, PersistentLevel, LevelVTable);
				}
			}
		}

		MD7::Globals::GLogger.FmtWrite(ELogLevel::Info,
		    "SFG2GWORLD2 complete: {} slots checked, {} plausible\n", checked, found);

		return 0;
	}
};
