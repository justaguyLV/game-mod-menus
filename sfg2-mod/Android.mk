LOCAL_PATH := $(call my-dir)
include $(CLEAR_VARS)
LOCAL_MODULE := sfg2probe
LOCAL_SRC_FILES := probe.cpp
LOCAL_LDLIBS := -llog
LOCAL_CPPFLAGS := -std=c++17
include $(BUILD_SHARED_LIBRARY)
