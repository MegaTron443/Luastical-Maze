local obj = World.Get("Square")

obj:On(LuaHook.Update, function()
    log("Square called")
end)