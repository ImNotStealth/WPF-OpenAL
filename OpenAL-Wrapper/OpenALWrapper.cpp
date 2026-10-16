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

	void ALFW::Sourcef(unsigned int sid, ALenum param, float value)
	{
		alSourcef(sid, param, value);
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

	float ALFW::GetOffsetSeconds(unsigned int sid)
	{
		ALfloat seconds = 0.0f;
		alGetSourcef(sid, AL_SEC_OFFSET, &seconds);
		return seconds;
	}

	float ALFW::GetLength(unsigned int bid)
	{
		ALint size = 0, freq = 0, channels = 0, bits = 0;
		alGetBufferi(bid, AL_SIZE, &size);
		alGetBufferi(bid, AL_FREQUENCY, &freq);
		alGetBufferi(bid, AL_CHANNELS, &channels);
		alGetBufferi(bid, AL_BITS, &bits);
		AllocConsole();
		FILE* f;
		freopen_s(&f, "CONOUT$", "w", stdout);
		printf("size=%d freq=%d ch=%d bits=%d err=0x%x\n", size, freq, channels, bits, alGetError());
		float duration = (float)size / (freq * channels * (bits / 8));
		return duration;
	}
}