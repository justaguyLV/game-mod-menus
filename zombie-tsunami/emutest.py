import struct,sys
from unicorn import *
from unicorn.arm_const import *
def run(path,ids):
    d=open(path,'rb').read()
    uc=Uc(UC_ARCH_ARM,UC_MODE_THUMB)
    B=0x10000000
    uc.mem_map(B,(0x3906e0+0xfff)&~0xfff); uc.mem_write(B,d[:0x3906e0])
    OBJ=0x20000000; uc.mem_map(OBJ,0x2000)
    # fake stats object: stat[i] = float(100+i) at OBJ+0xe14+i*4
    for i in range(300): uc.mem_write(OBJ+0xe14+i*4,struct.pack('<f',100.0+i))
    RET=0x30000000; uc.mem_map(RET,0x1000); uc.mem_write(RET,b'\x00\xbf'*4)
    STK=0x40000000; uc.mem_map(STK,0x1000)
    out={}
    for i in ids:
        uc.reg_write(UC_ARM_REG_R0,OBJ); uc.reg_write(UC_ARM_REG_R1,i)
        uc.reg_write(UC_ARM_REG_SP,STK+0x800); uc.reg_write(UC_ARM_REG_LR,RET|1)
        uc.emu_start((B+0xb5d36)|1,RET,count=100)
        r0=uc.reg_read(UC_ARM_REG_R0)
        out[i]=struct.unpack('<f',struct.pack('<I',r0))[0]
    return out
ids=[0,1,2,3,4,6,0x1a,0x1b,0x1c,299]
a=run(sys.argv[1],ids)
b=run(sys.argv[2],ids)
print("id   original      patched")
ok=True
for i in ids:
    flag=" <== boosted" if a[i]!=b[i] else ""
    print(f"{i:#04x} {a[i]:>12.1f} {b[i]:>12.1f}{flag}")
    if i in (3,0x1b): ok&= (b[i]==9999999.0)
    else: ok&= (a[i]==b[i])
print("RESULT:", "PASS" if ok else "FAIL")
sys.exit(0 if ok else 1)
