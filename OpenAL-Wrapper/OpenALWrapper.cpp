#include "pch.h"

#include "OpenALWrapper.h"

#include "framework/Framework.h"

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
}