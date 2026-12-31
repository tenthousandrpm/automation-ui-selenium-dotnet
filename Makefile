BROWSERS ?= chrome
FILTER ?=
CATEGORY ?=

_FILTER = $(if $(CATEGORY),TestCategory=$(CATEGORY),$(FILTER))

.PHONY: test test-local

# Runs in Docker, as the current user so that the reports are not owned by root.
test:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser ---"; \
		docker compose up -d --wait $$browser; \
		BROWSER=$$browser docker compose run --build --rm --user "$$(id -u):$$(id -g)" tests \
			$(if $(_FILTER),--filter "$(_FILTER)"); \
		docker compose stop $$browser; \
	done

# Runs on this machine: needs the .NET 8 SDK and the browser.
test-local:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser (local) ---"; \
		BROWSER=$$browser dotnet test src/AutomationUISelenium/AutomationUISelenium.csproj \
			--logger "trx;LogFileName=results.trx" --results-directory reports \
			$(if $(_FILTER),--filter "$(_FILTER)"); \
	done
