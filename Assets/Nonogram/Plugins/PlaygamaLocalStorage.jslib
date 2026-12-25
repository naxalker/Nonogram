// Replaces LocalStorage.jslib of PluginYourGames in Playgama builds, see PlaygamaBuildFilter.
// Playgama requirement 3.2.1: the game must not write to the browser storage past the Bridge.
mergeInto(LibraryManager.library, {
	TrySetKey_LocalStorage_js: function (key, value) { return 0; },
	SetKey_LocalStorage_js: function (key, value) { },
	GetKey_LocalStorage_js: function (key) { return 0; },
	HasKey_LocalStorage_js: function (key) { return 0; },
	DeleteKey_LocalStorage_js: function (key) { },
	ClearAllKeys_LocalStorage_js: function () { },
});
