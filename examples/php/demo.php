<?php
declare(strict_types=1);
/**
 * VrelonLayout — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './vrelonlayout_ffi.so';
if (!is_file($libPath)) {
    echo "VrelonLayout PHP FFI Demo — Set RENDERLABELS_SDK_LIB to vrelonlayout_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cl_api_version(void);", $libPath);
echo "VrelonLayout Engine Version: " . FFI::string($ffi->cl_api_version()) . "\n";
