#include "pch.h"
#include "OpenALWrapper.h"

#include "framework/Framework.h"

#include <cstdio>
#include <iostream>
#include <windows.h>
#include <msclr/marshal.h>
#include <msclr/marshal_cppstd.h>
using namespace msclr::interop;

namespace OpenALWrapper
{
	void ALFW::Init()
	{
		ALFWInit();
	}

	bool ALFW::InitOpenAL()
	{
		return ALFWInitOpenAL();
	}

	void ALFW::Shutdown()
	{
		ALFWShutdown();
	}

	void ALFW::GenBuffers(array<unsigned int>^ buffers)
	{
		pin_ptr<unsigned int> p = &buffers[0];
		alGenBuffers(buffers->Length, p);
	}

	void ALFW::GenSources(array<unsigned int>^ sources)
	{
		pin_ptr<unsigned int> p = &sources[0];
		alGenSources(sources->Length, p);
	}

	bool ALFW::LoadWaveToBuffer(System::String^ path, unsigned int buffer)
	{
		marshal_context ctx;
		const char* nativePath = ctx.marshal_as<const char*>(path);
		AllocConsole();
		FILE* f;
		freopen_s(&f, "CONOUT$", "w", stdout);
		std::cout << nativePath << std::endl;
		return ALFWLoadWaveToBuffer(nativePath, buffer);
	}

	bool ALFW::LoadOggToBuffer(System::String^ path, unsigned int buffer)
	{
		marshal_context ctx;
		const char* nativePath = ctx.marshal_as<const char*>(path);
		return ALFWLoadOggToBuffer(nativePath, buffer);
	}

	void ALFW::Sourcei(unsigned int sid, ALenum param, int value)
	{
		alSourcei(sid, param, value);
	}

	void ALFW::SourcePlay(unsigned int sid)
	{
		alSourcePlay(sid);
	}

	void ALFW::SourcePause(unsigned int sid)
	{
		alSourcePause(sid);
	}

	void ALFW::SourceStop(unsigned int sid)
	{
		alSourceStop(sid);
	}
}