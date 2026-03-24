BROWSERS ?= chrome

.PHONY: test test-docker

test:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser ---"; \
		BROWSER=$$browser dotnet test src/AutomationUISelenium/AutomationUISelenium.csproj; \
	done

test-docker:
	@for browser in $(BROWSERS); do \
		echo "--- Running tests in $$browser (docker) ---"; \
		docker compose up -d --wait $$browser; \
		BROWSER=$$browser docker compose run --rm tests; \
		docker compose stop $$browser; \
	done
