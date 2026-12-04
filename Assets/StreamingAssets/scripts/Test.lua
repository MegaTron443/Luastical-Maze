local obj = World.Get("Button1")

obj:On(LuaHook.Call, function()
    log("Button called")
end)